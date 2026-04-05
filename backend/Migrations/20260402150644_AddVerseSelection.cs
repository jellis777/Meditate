using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Meditate.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddVerseSelection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VerseSelections",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DailyMeditationId = table.Column<int>(type: "int", nullable: false),
                    ReferenceLabel = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    VerseTextSnapshot = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VerseSelections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VerseSelections_DailyMeditations_DailyMeditationId",
                        column: x => x.DailyMeditationId,
                        principalTable: "DailyMeditations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VerseSelections_DailyMeditationId_ReferenceLabel",
                table: "VerseSelections",
                columns: new[] { "DailyMeditationId", "ReferenceLabel" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VerseSelections");
        }
    }
}
