namespace EduPay.Infrastructure;

/// Infrastructure service registrations (EF Core, caches, security, OTP).
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var useInMemory = config.GetValue("UseInMemoryDb", true);

        if (useInMemory)
        {
            services.AddDbContext<AppDbContext>(opt =>
            {
                // NOTE: InMemory is for demo/dev only.
                opt.UseInMemoryDatabase("EduPay.InMemory");
            });
        }
        else
        {
            var cs = config.GetConnectionString("Postgres");
            if (string.IsNullOrWhiteSpace(cs))
            {
                throw new InvalidOperationException(
                    "Postgres connection string is required when UseInMemoryDb is false. Configure ConnectionStrings__Postgres or the matching appsettings file.");
            }

            services.AddDbContext<AppDbContext>(opt =>
            {
                opt.UseNpgsql(cs);
            });
        }

        // Expose DbContext to Application layer via an abstraction.
        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

        // Cache: prefer Redis if configured, otherwise fallback to in-memory distributed cache.
        var redis = config.GetConnectionString("Redis");
        if (!string.IsNullOrWhiteSpace(redis))
        {
            services.AddStackExchangeRedisCache(o => o.Configuration = redis);
        }
        else
        {
            services.AddDistributedMemoryCache();
        }

        // Memory cache (explicit requirement).
        services.AddMemoryCache();
        services.Configure<SmtpOptions>(config.GetSection("Smtp"));

        // Security services.
        services.Configure<JwtSettings>(config.GetSection("Jwt"));
        services.AddSingleton<PasswordHasher>();
        services.AddSingleton<JwtTokenService>();

        services.AddSingleton<IJwtService>(sp => sp.GetRequiredService<JwtTokenService>());
        services.AddScoped<IPasswordHasher, PasswordHasherAdapter>();

        services.AddScoped<IRefreshTokenService, RefreshTokenServiceImpl>();
        services.AddScoped<IEmailSender, SmtpEmailSender>();
        services.AddScoped(typeof(IAppLogger<>), typeof(AppLogger<>));
        services.AddHttpContextAccessor();

        // Auth-related abstractions (User model)
        services.AddScoped<EduPay.Application.Common.Interfaces.IUserRepository, UserRepository>();
        services.AddScoped<EduPay.Application.Common.Interfaces.ICurrentUserService, CurrentUserService>();
        services.AddScoped<EduPay.Application.Common.Interfaces.IOtpRepository, OtpRepository>();

        // Repositories
        services.AddScoped<EduPay.Application.Common.Interfaces.IStudentRepository, EduPay.Infrastructure.Repositories.StudentRepository>();
        services.AddScoped<EduPay.Application.Common.Interfaces.IClassRepository, EduPay.Infrastructure.Repositories.ClassRepository>();
        services.AddScoped<EduPay.Application.Common.Interfaces.ISchoolRepository, EduPay.Infrastructure.Repositories.SchoolRepository>();
        services.AddScoped<EduPay.Application.Common.Interfaces.IExcelImportService, EduPay.Infrastructure.Services.ExcelImportService>();
        services.AddScoped<EduPay.Application.Common.Interfaces.IStudentCsvImportService, EduPay.Infrastructure.Services.StudentCsvImportService>();
        services.AddScoped<EduPay.Application.Common.Interfaces.IReportExportService, EduPay.Infrastructure.Services.ReportExportService>();
        services.AddSingleton<EduPay.Infrastructure.Reporting.EduPayReportProviderAsync>();
        services.AddSingleton<DevExpress.XtraReports.Services.IReportProvider>(sp => sp.GetRequiredService<EduPay.Infrastructure.Reporting.EduPayReportProviderAsync>());
        services.AddSingleton<DevExpress.XtraReports.Services.IReportProviderAsync>(sp => sp.GetRequiredService<EduPay.Infrastructure.Reporting.EduPayReportProviderAsync>());
        services.AddScoped<EduPay.Application.Common.Interfaces.ICacheService, EduPay.Infrastructure.Services.CacheService>();
        services.AddScoped<EduPay.Application.Common.Interfaces.ICsvImportService, EduPay.Infrastructure.Services.CsvImportService>();
        services.AddScoped<EduPay.Application.Common.Interfaces.ITemplateExportService, EduPay.Infrastructure.Services.TemplateExportService>();

        return services;
    }
}
