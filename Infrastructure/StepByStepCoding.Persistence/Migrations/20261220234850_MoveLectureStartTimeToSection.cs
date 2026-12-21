using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StepByStepCoding.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MoveLectureStartTimeToSection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Lectures_SectionId_ScheduledStart",
                table: "Lectures");

            migrationBuilder.DropColumn(
                name: "ScheduledStart",
                table: "Lectures");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "StartDateTime",
                table: "Sections",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.CreateIndex(
                name: "IX_Lectures_SectionId",
                table: "Lectures",
                column: "SectionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Lectures_SectionId",
                table: "Lectures");

            migrationBuilder.DropColumn(
                name: "StartDateTime",
                table: "Sections");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ScheduledStart",
                table: "Lectures",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.CreateIndex(
                name: "IX_Lectures_SectionId_ScheduledStart",
                table: "Lectures",
                columns: new[] { "SectionId", "ScheduledStart" });
        }
    }
}
