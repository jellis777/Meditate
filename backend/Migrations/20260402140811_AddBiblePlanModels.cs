using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Meditate.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddBiblePlanModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BiblePlans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DurationDays = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BiblePlans", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BiblePlanDays",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BiblePlanId = table.Column<int>(type: "int", nullable: false),
                    DayNumber = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Theme = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BiblePlanDays", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BiblePlanDays_BiblePlans_BiblePlanId",
                        column: x => x.BiblePlanId,
                        principalTable: "BiblePlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BiblePlanDayReadings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BiblePlanDayId = table.Column<int>(type: "int", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    Book = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartChapter = table.Column<int>(type: "int", nullable: false),
                    StartVerse = table.Column<int>(type: "int", nullable: true),
                    EndChapter = table.Column<int>(type: "int", nullable: true),
                    EndVerse = table.Column<int>(type: "int", nullable: true),
                    ReferenceLabel = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BiblePlanDayReadings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BiblePlanDayReadings_BiblePlanDays_BiblePlanDayId",
                        column: x => x.BiblePlanDayId,
                        principalTable: "BiblePlanDays",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BiblePlanDayReadings_BiblePlanDayId_SortOrder",
                table: "BiblePlanDayReadings",
                columns: new[] { "BiblePlanDayId", "SortOrder" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BiblePlanDays_BiblePlanId_DayNumber",
                table: "BiblePlanDays",
                columns: new[] { "BiblePlanId", "DayNumber" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BiblePlanDayReadings");

            migrationBuilder.DropTable(
                name: "BiblePlanDays");

            migrationBuilder.DropTable(
                name: "BiblePlans");
        }
    }
}
