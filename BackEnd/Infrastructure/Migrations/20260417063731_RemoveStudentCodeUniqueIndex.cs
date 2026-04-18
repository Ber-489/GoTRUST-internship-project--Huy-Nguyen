using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveStudentCodeUniqueIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP INDEX IF EXISTS edupay."IX_Students_StudentCode";
                CREATE INDEX IF NOT EXISTS "IX_Students_StudentCode"
                ON edupay."Students" ("StudentCode");
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP INDEX IF EXISTS edupay."IX_Students_StudentCode";
                CREATE UNIQUE INDEX IF NOT EXISTS "IX_Students_StudentCode"
                ON edupay."Students" ("StudentCode");
                """);
        }
    }
}
