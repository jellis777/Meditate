using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Meditate.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddAiGeneratedAtToDailyMeditation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AiGeneratedAt",
                table: "DailyMeditations",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AiGeneratedAt",
                table: "DailyMeditations");
        }
    }
}
