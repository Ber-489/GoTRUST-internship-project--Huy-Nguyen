namespace EduPay.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddApiLayer(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        ValidateProductionConfiguration(configuration, environment);

        services.AddControllersWithViews();

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
            {
                Title = "EduPay API",
                Version = "v1",
            });
        });

        services.AddCors(opt =>
        {
            opt.AddPolicy("Frontend", p =>
            {
                p.WithOrigins("http://localhost:5173")
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });

        services.AddCarter();

        var jwt = configuration.GetSection("Jwt").Get<JwtSettings>() ?? new JwtSettings();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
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
        services.AddAuthorization();

        services.AddRateLimiter(opt =>
        {
            opt.AddFixedWindowLimiter("auth", limiter =>
            {
                limiter.Window = TimeSpan.FromMinutes(1);
                limiter.PermitLimit = 60;
                limiter.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
                limiter.QueueLimit = 0;
            });
        });

        var hangfireConn = configuration.GetConnectionString("Postgres");
        if (!string.IsNullOrWhiteSpace(hangfireConn) && configuration.GetValue("UseInMemoryDb", true) is false)
        {
            services.AddHangfire(cfg => cfg.UsePostgreSqlStorage(o => o.UseNpgsqlConnection(hangfireConn)));
            services.AddHangfireServer();
            services.AddScoped<OtpCleanupRecurringJob>();
        }

        services.AddTransient<ExceptionHandlingMiddleware>();
        services.AddHostedService<DbSeederHostedService>();

        DevExpress.Utils.DeserializationSettings.RegisterTrustedClass(typeof(System.Data.DataTable));
        DevExpress.Utils.BindToTypePolicy.RegisterTrustedType(typeof(System.Data.DataTable));
        services.ConfigureReportingServices(static configurator => configurator.UseAsyncEngine());
        services.AddDevExpressControls();
        services.AddSingleton<EduPayReportStorageWebExtension>();
        services.AddSingleton<IWebDocumentViewerReportResolver, EduPayWebDocumentViewerReportResolver>();

        return services;
    }

    public static WebApplication UseApiLayer(this WebApplication app)
    {
        var reportStorage = app.Services.GetRequiredService<EduPayReportStorageWebExtension>();
        reportStorage.EnsureDefaultLayoutsCreated();
        ReportStorageWebExtension.RegisterExtensionGlobal(reportStorage);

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

        app.MapGet("/api/health", () => Results.Ok(new { ok = true, time = DateTime.UtcNow }));

        // Carter modules are the default API style for business endpoints.
        app.MapCarter();

        // Keep controllers only for framework-driven integration endpoints (DevExpress viewer callbacks).
        // Do not add business APIs to MVC controllers; use Carter endpoints instead.
        app.UseDevExpressControls();
        app.MapControllers();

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

        var configuration = app.Services.GetRequiredService<IConfiguration>();
        var hangfireConn = configuration.GetConnectionString("Postgres");
        if (!string.IsNullOrWhiteSpace(hangfireConn) && configuration.GetValue("UseInMemoryDb", true) is false)
        {
            using var scope = app.Services.CreateScope();
            var recurringJobManager = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();
            recurringJobManager.AddOrUpdate<OtpCleanupRecurringJob>(
                "otp-cleanup-hourly",
                job => job.ExecuteAsync(),
                Cron.Hourly(),
                new RecurringJobOptions
                {
                    TimeZone = TimeZoneInfo.Utc,
                });
        }

        return app;
    }

    private static void ValidateProductionConfiguration(IConfiguration configuration, IHostEnvironment environment)
    {
        if (!environment.IsProduction())
            return;

        if (configuration.GetValue("UseInMemoryDb", true))
            throw new InvalidOperationException("UseInMemoryDb must be false in production.");

        var postgresConn = configuration.GetConnectionString("Postgres");
        if (string.IsNullOrWhiteSpace(postgresConn))
            throw new InvalidOperationException("ConnectionStrings:Postgres is required in production.");

        var mongoConn = configuration.GetConnectionString("Mongo");
        if (string.IsNullOrWhiteSpace(mongoConn))
            throw new InvalidOperationException("ConnectionStrings:Mongo is required in production for centralized logs.");
    }
}
