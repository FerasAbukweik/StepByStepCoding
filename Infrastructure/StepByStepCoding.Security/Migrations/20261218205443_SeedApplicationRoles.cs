using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StepByStepCoding.Security.Migrations
{
    public partial class SeedApplicationRoles : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Existing installations may already have these roles under different IDs.
            migrationBuilder.Sql("""
                INSERT INTO [AspNetRoles] ([Id], [ConcurrencyStamp], [Name], [NormalizedName])
                SELECT [seed].[Id], [seed].[Id], [seed].[Name], [seed].[NormalizedName]
                FROM (VALUES
                    ('019b532d-00d0-71f2-b381-30f868bbc233', N'Admin', N'ADMIN'),
                    ('019b532d-00d0-71f2-b381-30f868bbc234', N'Instructor', N'INSTRUCTOR'),
                    ('019b532d-00d0-71f2-b381-30f868bbc235', N'Student', N'STUDENT')
                ) AS [seed] ([Id], [Name], [NormalizedName])
                WHERE NOT EXISTS (
                    SELECT 1 FROM [AspNetRoles] WITH (UPDLOCK, HOLDLOCK)
                    WHERE [NormalizedName] = [seed].[NormalizedName]
                );
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Preserve roles and memberships. Some of these rows may predate this migration.
        }
    }
}
