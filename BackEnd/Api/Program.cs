// Load .env before creating the builder so environment-backed configuration can see it.
DotNetEnv.Env.Load();

var builder = WebApplication.CreateBuilder(args);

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

// ==== Infrastructure (EF Core, cache, security, OTP) ====
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddApiLayer(builder.Configuration, builder.Environment);

var app = builder.Build();
app.UseApiLayer();
app.Run();
