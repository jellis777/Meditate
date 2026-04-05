using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Meditate.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddDailyMeditation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DailyMeditations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MeditationDate = table.Column<DateOnly>(type: "date", nullable: false),
                    BiblePlanDayId = table.Column<int>(type: "int", nullable: true),
                    CustomSummary = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyMeditations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DailyMeditations_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DailyMeditations_BiblePlanDays_BiblePlanDayId",
                        column: x => x.BiblePlanDayId,
                        principalTable: "BiblePlanDays",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DailyMeditations_BiblePlanDayId",
                table: "DailyMeditations",
                column: "BiblePlanDayId");

            migrationBuilder.CreateIndex(
                name: "IX_DailyMeditations_UserId_MeditationDate",
                table: "DailyMeditations",
                columns: new[] { "UserId", "MeditationDate" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DailyMeditations");
        }
    }
}
