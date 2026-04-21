using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPrimaryBranchIdToSchool : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "PrimaryBranchId",
                schema: "edupay",
                table: "Schools",
                type: "uuid",
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE edupay."Schools" s
                SET "PrimaryBranchId" = sub."Id"
                FROM (
                  SELECT DISTINCT ON (b."SchoolId") b."SchoolId", b."Id"
                  FROM edupay."Branches" b
                  WHERE NOT b."IsDeleted"
                  ORDER BY b."SchoolId", b."Code"
                ) sub
                WHERE s."Id" = sub."SchoolId" AND s."PrimaryBranchId" IS NULL;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PrimaryBranchId",
                schema: "edupay",
                table: "Schools");
        }
    }
}
