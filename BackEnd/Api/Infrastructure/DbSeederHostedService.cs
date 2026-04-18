namespace EduPay.Api.Infrastructure;

public sealed class DbSeederHostedService : IHostedService
{
    private readonly IServiceProvider _sp;
    private readonly ILogger<DbSeederHostedService> _logger;
    private readonly IConfiguration _configuration;

    public DbSeederHostedService(
        IServiceProvider sp,
        ILogger<DbSeederHostedService> logger,
        IConfiguration configuration)
    {
        _sp = sp;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = _sp.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<PasswordHasher>();
        var seedDemoData = _configuration.GetValue("SeedDemoData", false);

        if (db.Database.IsInMemory())
        {
            await db.Database.EnsureCreatedAsync(cancellationToken);
        }
        else
        {
            await EnsureRelationalDatabaseReadyAsync(db, cancellationToken);
            await EnsureAcademicYearSchemaAsync(db, cancellationToken);
        }

        if (!seedDemoData)
        {
            _logger.LogInformation("SeedDemoData disabled. Skipping demo seed data.");
            return;
        }

        if (!await db.Users.AnyAsync(cancellationToken))
        {
            _logger.LogInformation("Seeding default admin user");

            db.Users.Add(new User
            {
                Email = "admin@edupay.local",
                FullName = "Admin EduPay",
                Role = UserRole.Admin,
                PasswordHash = hasher.Hash("Admin@123"),
            });
        }

        if (!await db.Schools.AnyAsync(cancellationToken))
        {
            _logger.LogInformation("Seeding default school profile");

            var school = new School(
                "Trường Tiểu học Mẫu",
                "000001",
                "Công lập",
                "Tiểu học",
                "123 Đường ABC",
                "0123456789",
                "school@edupay.local",
                "0123456789",
                "https://edupay.local",
                "Nguyễn Văn Hiệu trưởng",
                isPrimary: true);
            db.Schools.Add(school);
        }

        var schoolEntity = await db.Schools.FirstOrDefaultAsync(cancellationToken);
        if (schoolEntity != null && !await db.Branches.AnyAsync(x => x.Id == schoolEntity.Id, cancellationToken))
        {
            _logger.LogInformation("Seeding default main branch");

            db.Branches.Add(new Branch
            {
                Id = schoolEntity.Id,
                Name = schoolEntity.Name,
                Code = schoolEntity.Code,
                Type = schoolEntity.SchoolType,
                Level = schoolEntity.Level,
                Address = schoolEntity.Address,
                PhoneNumber = schoolEntity.PhoneNumber,
                Email = schoolEntity.Email,
                TaxCode = schoolEntity.TaxCode,
                SchoolId = schoolEntity.Id,
            });
        }

        if (!await db.AcademicYears.AnyAsync(cancellationToken))
        {
            _logger.LogInformation("Seeding academic years");

            db.AcademicYears.Add(new AcademicYear
            {
                SchoolId = schoolEntity?.Id ?? Guid.Empty,
                Name = "2025-2026",
                Description = "Năm học hiện tại",
                StartDate = new DateOnly(2025, 9, 5),
                EndDate = new DateOnly(2026, 5, 31),
                IsCurrent = true,
            });
        }

        var defaultAcademicYear = await db.AcademicYears
            .OrderByDescending(x => x.IsCurrent)
            .ThenBy(x => x.StartDate)
            .FirstOrDefaultAsync(cancellationToken);

        if (defaultAcademicYear != null)
        {
            await db.Database.ExecuteSqlRawAsync(
                """
                UPDATE edupay."Classes"
                SET "AcademicYearId" = {0}
                WHERE "AcademicYearId" IS NULL
                """,
                defaultAcademicYear.Id);

            await db.Database.ExecuteSqlRawAsync(
                """
                UPDATE edupay."GradeLevels"
                SET "AcademicYearId" = {0}
                WHERE "AcademicYearId" IS NULL
                """,
                defaultAcademicYear.Id);

            await db.Database.ExecuteSqlRawAsync(
                """
                UPDATE edupay."Teachers"
                SET "AcademicYearId" = {0}
                WHERE "AcademicYearId" IS NULL
                """,
                defaultAcademicYear.Id);
        }

        if (!await db.GradeLevels.AnyAsync(cancellationToken))
        {
            _logger.LogInformation("Seeding grade levels");
            db.GradeLevels.AddRange(
                new GradeLevel { SchoolId = schoolEntity?.Id ?? Guid.Empty, Name = "Khối 1", Status = "Hoạt động", AcademicYearId = defaultAcademicYear?.Id },
                new GradeLevel { SchoolId = schoolEntity?.Id ?? Guid.Empty, Name = "Khối 2", Status = "Hoạt động", AcademicYearId = defaultAcademicYear?.Id },
                new GradeLevel { SchoolId = schoolEntity?.Id ?? Guid.Empty, Name = "Khối 3", Status = "Hoạt động", AcademicYearId = defaultAcademicYear?.Id }
            );
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private async Task EnsureRelationalDatabaseReadyAsync(AppDbContext db, CancellationToken cancellationToken)
    {
        await db.Database.MigrateAsync(cancellationToken);

        if (await TableExistsAsync(db, "Teachers", cancellationToken))
        {
            return;
        }

        _logger.LogWarning(
            "EF migration history exists but application tables are missing. Resetting __EFMigrationsHistory and re-running migrations.");

        await db.Database.ExecuteSqlRawAsync(
            """
            DELETE FROM public."__EFMigrationsHistory";
            """,
            cancellationToken);

        await db.Database.MigrateAsync(cancellationToken);
    }

    private static async Task<bool> TableExistsAsync(AppDbContext db, string tableName, CancellationToken cancellationToken)
    {
        var connection = db.Database.GetDbConnection();
        var shouldCloseConnection = connection.State != System.Data.ConnectionState.Open;
        if (shouldCloseConnection)
        {
            await connection.OpenAsync(cancellationToken);
        }

        await using var command = connection.CreateCommand();
        command.CommandText =
            """
            SELECT EXISTS (
                SELECT 1
                FROM information_schema.tables
                WHERE table_schema = 'edupay' AND table_name = @tableName
            );
            """;

        var parameter = command.CreateParameter();
        parameter.ParameterName = "@tableName";
        parameter.Value = tableName;
        command.Parameters.Add(parameter);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        if (shouldCloseConnection)
        {
            await connection.CloseAsync();
        }

        return result is bool exists && exists;
    }

    private static async Task EnsureAcademicYearSchemaAsync(AppDbContext db, CancellationToken cancellationToken)
    {
        await db.Database.ExecuteSqlRawAsync(
            """
            ALTER TABLE IF EXISTS edupay."Classes"
            ADD COLUMN IF NOT EXISTS "AcademicYearId" uuid NULL;
            """,
            cancellationToken);

        await db.Database.ExecuteSqlRawAsync(
            """
            ALTER TABLE IF EXISTS edupay."GradeLevels"
            ADD COLUMN IF NOT EXISTS "AcademicYearId" uuid NULL,
            ADD COLUMN IF NOT EXISTS "SchoolId" uuid NULL;
            """,
            cancellationToken);

        await db.Database.ExecuteSqlRawAsync(
            """
            ALTER TABLE IF EXISTS edupay."AcademicYears"
            ADD COLUMN IF NOT EXISTS "SchoolId" uuid NULL;
            """,
            cancellationToken);

        await db.Database.ExecuteSqlRawAsync(
            """
            ALTER TABLE IF EXISTS edupay."Schools"
            ADD COLUMN IF NOT EXISTS "ParentSchoolId" uuid NULL,
            ADD COLUMN IF NOT EXISTS "IsPrimary" boolean NOT NULL DEFAULT FALSE;
            """,
            cancellationToken);

        await db.Database.ExecuteSqlRawAsync(
            """
            ALTER TABLE IF EXISTS edupay."Teachers"
            ADD COLUMN IF NOT EXISTS "AcademicYearId" uuid NULL;
            """,
            cancellationToken);

        await db.Database.ExecuteSqlRawAsync(
            """
            ALTER TABLE IF EXISTS edupay."Teachers"
            ADD COLUMN IF NOT EXISTS "SchoolId" uuid NULL,
            ADD COLUMN IF NOT EXISTS "BranchId" uuid NULL;
            """,
            cancellationToken);

        await db.Database.ExecuteSqlRawAsync(
            """
            ALTER TABLE IF EXISTS edupay."Teachers"
            ALTER COLUMN "Department" DROP NOT NULL;
            """,
            cancellationToken);

        await db.Database.ExecuteSqlRawAsync(
            """
            ALTER TABLE IF EXISTS edupay."Students"
            ADD COLUMN IF NOT EXISTS "Address" text NULL,
            ADD COLUMN IF NOT EXISTS "ParentName" text NULL,
            ADD COLUMN IF NOT EXISTS "ParentPhone" text NULL,
            ADD COLUMN IF NOT EXISTS "StudentType" text NULL;
            """,
            cancellationToken);

        await db.Database.ExecuteSqlRawAsync(
            """
            DROP INDEX IF EXISTS edupay."IX_Teachers_TeacherCode";
            """,
            cancellationToken);

        await db.Database.ExecuteSqlRawAsync(
            """
            CREATE UNIQUE INDEX IF NOT EXISTS "IX_Teachers_TeacherCode_AcademicYearId_SchoolId"
            ON edupay."Teachers" ("TeacherCode", "AcademicYearId", "SchoolId");
            """,
            cancellationToken);

        var school = await db.Schools.FirstOrDefaultAsync(cancellationToken);
        if (school != null)
        {
            await db.Database.ExecuteSqlRawAsync(
                """
                UPDATE edupay."Schools"
                SET "IsPrimary" = TRUE
                WHERE "Id" = {0} AND COALESCE("ParentSchoolId", "Id") = "Id";
                """,
                school.Id);

            var branch = await db.Branches.FirstOrDefaultAsync(x => x.SchoolId == school.Id, cancellationToken);
            if (branch != null)
            {
                await db.Database.ExecuteSqlRawAsync(
                    """
                    UPDATE edupay."Teachers"
                    SET "SchoolId" = {0}, "BranchId" = {1}
                    WHERE "SchoolId" IS NULL OR "BranchId" IS NULL;
                    """,
                    school.Id,
                    branch.Id);
            }

            await db.Database.ExecuteSqlRawAsync(
                """
                UPDATE edupay."Teachers" t
                SET "SchoolId" = t."BranchId"
                WHERE t."BranchId" IS NOT NULL
                  AND (t."SchoolId" IS NULL OR t."SchoolId" <> t."BranchId");
                """,
                cancellationToken);

            await db.Database.ExecuteSqlRawAsync(
                """
                UPDATE edupay."AcademicYears"
                SET "SchoolId" = {0}
                WHERE "SchoolId" IS NULL;
                """,
                school.Id);

            await db.Database.ExecuteSqlRawAsync(
                """
                UPDATE edupay."GradeLevels"
                SET "SchoolId" = {0}
                WHERE "SchoolId" IS NULL;
                """,
                school.Id);

            var secondaryBranches = await db.Branches
                .Where(x => x.SchoolId == school.Id && x.Id != school.Id && !x.IsDeleted)
                .ToListAsync(cancellationToken);

            foreach (var secondaryBranch in secondaryBranches)
            {
                var siblingSchool = await db.Schools.FirstOrDefaultAsync(x => x.Id == secondaryBranch.Id, cancellationToken);
                if (siblingSchool != null)
                {
                    siblingSchool.SetHierarchy(false, school.Id);
                    siblingSchool.Update(
                        secondaryBranch.Name,
                        secondaryBranch.Code,
                        secondaryBranch.Type,
                        secondaryBranch.Level,
                        secondaryBranch.Address,
                        secondaryBranch.PhoneNumber,
                        secondaryBranch.Email,
                        secondaryBranch.TaxCode,
                        string.Empty,
                        string.Empty);
                    continue;
                }

                db.Schools.Add(new School(
                    secondaryBranch.Name,
                    secondaryBranch.Code,
                    secondaryBranch.Type,
                    secondaryBranch.Level,
                    secondaryBranch.Address,
                    secondaryBranch.PhoneNumber,
                    secondaryBranch.Email,
                    secondaryBranch.TaxCode,
                    string.Empty,
                    string.Empty,
                    isPrimary: false,
                    parentSchoolId: school.Id)
                {
                    Id = secondaryBranch.Id
                });
            }

            await db.SaveChangesAsync(cancellationToken);
        }
    }
}
