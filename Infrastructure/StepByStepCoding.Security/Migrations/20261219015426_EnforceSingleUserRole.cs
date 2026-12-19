using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StepByStepCoding.Security.Migrations
{
    /// <inheritdoc />
    public partial class EnforceSingleUserRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Keep the highest existing role for accounts created before single-role signup.
            migrationBuilder.Sql("""
                WITH [RankedMemberships] AS (
                    SELECT
                        [membership].[UserId],
                        [membership].[RoleId],
                        ROW_NUMBER() OVER (
                            PARTITION BY [membership].[UserId]
                            ORDER BY
                                CASE [role].[NormalizedName]
                                    WHEN N'ADMIN' THEN 0
                                    WHEN N'INSTRUCTOR' THEN 1
                                    WHEN N'STUDENT' THEN 2
                                    ELSE 3
                                END,
                                [membership].[RoleId]
                        ) AS [Rank]
                    FROM [AspNetUserRoles] AS [membership]
                    INNER JOIN [AspNetRoles] AS [role] ON [role].[Id] = [membership].[RoleId]
                )
                DELETE [membership]
                FROM [AspNetUserRoles] AS [membership]
                INNER JOIN [RankedMemberships] AS [ranked]
                    ON [ranked].[UserId] = [membership].[UserId]
                    AND [ranked].[RoleId] = [membership].[RoleId]
                WHERE [ranked].[Rank] > 1;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_UserId",
                table: "AspNetUserRoles",
                column: "UserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Removing the constraint does not restore deleted memberships.
            migrationBuilder.DropIndex(
                name: "IX_AspNetUserRoles_UserId",
                table: "AspNetUserRoles");
        }
    }
}
