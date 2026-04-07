using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Meditate.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddAiFieldsToDailyMeditation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AiActionSuggestionsJson",
                table: "DailyMeditations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AiPrayerSuggestionsJson",
                table: "DailyMeditations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AiSummary",
                table: "DailyMeditations",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AiActionSuggestionsJson",
                table: "DailyMeditations");

            migrationBuilder.DropColumn(
                name: "AiPrayerSuggestionsJson",
                table: "DailyMeditations");

            migrationBuilder.DropColumn(
                name: "AiSummary",
                table: "DailyMeditations");
        }
    }
}
