// Load .env before creating the builder so environment-backed configuration can see it.
DotNetEnv.Env.Load();

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

// Production guardrails:
// - Never run with InMemory DB in production.
// - Require Postgres and Mongo connection strings.
if (builder.Environment.IsProduction())
{
    if (builder.Configuration.GetValue("UseInMemoryDb", true))
    {
        throw new InvalidOperationException("UseInMemoryDb must be false in production.");
    }

    var postgresConn = builder.Configuration.GetConnectionString("Postgres");
    if (string.IsNullOrWhiteSpace(postgresConn))
    {
        throw new InvalidOperationException("ConnectionStrings:Postgres is required in production.");
    }

    var mongoConn = builder.Configuration.GetConnectionString("Mongo");
    if (string.IsNullOrWhiteSpace(mongoConn))
    {
        throw new InvalidOperationException("ConnectionStrings:Mongo is required in production for centralized logs.");
    }
}

// ==== Logging (Serilog) ====
// We log to console for local debugging and to MongoDB if configured.
builder.Host.UseSerilog((ctx, lc) =>
{
    lc.ReadFrom.Configuration(ctx.Configuration);
    lc.Enrich.FromLogContext();
    lc.WriteTo.Console();

    var mongoConn = ctx.Configuration.GetConnectionString("Mongo");
    if (!string.IsNullOrWhiteSpace(mongoConn))
    {
        lc.WriteTo.MongoDBBson(mongoConn, collectionName: "edupay_logs");
    }
});

// ==== Swagger ====
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "EduPay API",
        Version = "v1"
    });
});

// ==== CORS ====
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("Frontend", p =>
    {
        // Allow the Vite dev server.
        p.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// ==== Infrastructure (EF Core, cache, security, OTP) ====
builder.Services.AddInfrastructure(builder.Configuration);

// ==== MediatR + FluentValidation ====
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<AssemblyMarker>());
builder.Services.AddValidatorsFromAssemblyContaining<AssemblyMarker>();
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

// ==== Carter (Minimal API modules) ====
builder.Services.AddCarter();

// ==== Auth (JWT) ====
var jwt = builder.Configuration.GetSection("Jwt").Get<JwtSettings>() ?? new JwtSettings();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.RequireHttpsMetadata = false;
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey)),
            ClockSkew = TimeSpan.FromSeconds(10),
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddApplication();

// ==== API Rate Limiting ====
builder.Services.AddRateLimiter(opt =>
{
    // Fixed window limiter for auth endpoints to reduce brute force.
    opt.AddFixedWindowLimiter("auth", limiter =>
    {
        limiter.Window = TimeSpan.FromMinutes(1);
        limiter.PermitLimit = 60;
        limiter.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
        limiter.QueueLimit = 0;
    });
});

// ==== Hangfire (scheduled jobs) ====
// If Postgres isn't configured/running, we still want the API to boot.
var hangfireConn = builder.Configuration.GetConnectionString("Postgres");
if (!string.IsNullOrWhiteSpace(hangfireConn) && builder.Configuration.GetValue("UseInMemoryDb", true) is false)
{
    builder.Services.AddHangfire(cfg => cfg.UsePostgreSqlStorage(o => o.UseNpgsqlConnection(hangfireConn)));
    builder.Services.AddHangfireServer();
    builder.Services.AddScoped<EduPay.Api.Infrastructure.OtpCleanupRecurringJob>();
}

// ==== Middleware / hosted services ====
builder.Services.AddTransient<ExceptionHandlingMiddleware>();
builder.Services.AddHostedService<DbSeederHostedService>();

builder.Services.AddDevExpressControls();


var app = builder.Build();

// ==== Swagger ====
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "EduPay API v1");
});

app.UseSerilogRequestLogging();
app.UseCors("Frontend");

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

// Health endpoint for quick checks.
app.MapGet("/api/health", () => Results.Ok(new { ok = true, time = DateTime.UtcNow }));

// Carter modules.
app.MapCarter();

// Map controllers (for DevExpress report viewer).
app.UseDevExpressControls();
app.MapControllers();

// Hangfire Dashboard (dev only).
if (app.Environment.IsDevelopment())
{
    try
    {
        app.UseHangfireDashboard("/hangfire");
    }
    catch
    {
        // If Hangfire is not configured, ignore.
    }
}

if (!string.IsNullOrWhiteSpace(hangfireConn) && builder.Configuration.GetValue("UseInMemoryDb", true) is false)
{
    // Real recurring job registration for periodic maintenance tasks.
    // Use DI-based manager to avoid static JobStorage initialization issues at startup.
    using var scope = app.Services.CreateScope();
    var recurringJobManager = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();
    recurringJobManager.AddOrUpdate<EduPay.Api.Infrastructure.OtpCleanupRecurringJob>(
        "otp-cleanup-hourly",
        job => job.ExecuteAsync(),
        Cron.Hourly(),
        new RecurringJobOptions
        {
            TimeZone = TimeZoneInfo.Utc
        });
}


app.Run();
