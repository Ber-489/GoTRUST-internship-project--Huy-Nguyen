using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AcademicYearBranchId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "BranchId",
                schema: "edupay",
                table: "AcademicYears",
                type: "uuid",
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE edupay."AcademicYears" y
                SET "BranchId" = s."PrimaryBranchId"
                FROM edupay."Schools" s
                WHERE y."SchoolId" = s."Id" AND y."BranchId" IS NULL AND s."PrimaryBranchId" IS NOT NULL;
                """);

            migrationBuilder.Sql(
                """
                UPDATE edupay."AcademicYears" y
                SET "BranchId" = sub."Id"
                FROM (
                  SELECT DISTINCT ON ("SchoolId") "SchoolId", "Id"
                  FROM edupay."Branches"
                  WHERE NOT "IsDeleted"
                  ORDER BY "SchoolId", "Code"
                ) sub
                WHERE y."SchoolId" = sub."SchoolId" AND y."BranchId" IS NULL;
                """);

            // SchoolId trên năm học có thể là School con; Branches.SchoolId luôn là tenant.
            migrationBuilder.Sql(
                """
                UPDATE edupay."AcademicYears" y
                SET "BranchId" = (
                  SELECT b."Id"
                  FROM edupay."Branches" b
                  WHERE NOT b."IsDeleted"
                    AND b."SchoolId" = (
                      SELECT COALESCE(s."ParentSchoolId", s."Id")
                      FROM edupay."Schools" s
                      WHERE s."Id" = y."SchoolId" AND NOT s."IsDeleted"
                      LIMIT 1
                    )
                  ORDER BY b."Code"
                  LIMIT 1
                )
                WHERE y."BranchId" IS NULL;
                """);

            // Legacy: SchoolId trùng Id bản ghi Branch.
            migrationBuilder.Sql(
                """
                UPDATE edupay."AcademicYears" y
                SET "BranchId" = b."Id"
                FROM edupay."Branches" b
                WHERE y."BranchId" IS NULL
                  AND b."Id" = y."SchoolId"
                  AND NOT b."IsDeleted";
                """);

            // Còn null: gán một branch bất kỳ (tránh fail NOT NULL).
            migrationBuilder.Sql(
                """
                UPDATE edupay."AcademicYears" y
                SET "BranchId" = fb."Id"
                FROM (
                  SELECT "Id"
                  FROM edupay."Branches"
                  WHERE NOT "IsDeleted"
                  ORDER BY "SchoolId", "Code"
                  LIMIT 1
                ) fb
                WHERE y."BranchId" IS NULL;
                """);

            migrationBuilder.AlterColumn<Guid>(
                name: "BranchId",
                schema: "edupay",
                table: "AcademicYears",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AcademicYears_BranchId",
                schema: "edupay",
                table: "AcademicYears",
                column: "BranchId");

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicYears_Branches_BranchId",
                schema: "edupay",
                table: "AcademicYears",
                column: "BranchId",
                principalSchema: "edupay",
                principalTable: "Branches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            // After backfill, duplicate (BranchId, Name) among non-deleted rows can exist; keep smallest Id, soft-delete the rest.
            migrationBuilder.Sql(
                """
                UPDATE edupay."AcademicYears" y
                SET "IsDeleted" = true,
                    "DeletedAtUtc" = NOW() AT TIME ZONE 'utc',
                    "DeletedBy" = 'migration:AcademicYearBranchId-dedupe'
                WHERE NOT y."IsDeleted"
                  AND EXISTS (
                    SELECT 1
                    FROM edupay."AcademicYears" other
                    WHERE NOT other."IsDeleted"
                      AND other."BranchId" = y."BranchId"
                      AND other."Name" = y."Name"
                      AND other."Id" < y."Id"
                  );
                """);

            migrationBuilder.Sql(
                """
                CREATE UNIQUE INDEX IF NOT EXISTS "IX_AcademicYears_BranchId_Name_Active"
                ON edupay."AcademicYears" ("BranchId", "Name")
                WHERE NOT "IsDeleted";
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """DROP INDEX IF EXISTS edupay."IX_AcademicYears_BranchId_Name_Active";""");

            migrationBuilder.DropForeignKey(
                name: "FK_AcademicYears_Branches_BranchId",
                schema: "edupay",
                table: "AcademicYears");

            migrationBuilder.DropIndex(
                name: "IX_AcademicYears_BranchId",
                schema: "edupay",
                table: "AcademicYears");

            migrationBuilder.DropColumn(
                name: "BranchId",
                schema: "edupay",
                table: "AcademicYears");
        }
    }
}
