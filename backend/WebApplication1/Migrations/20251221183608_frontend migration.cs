using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication1.Migrations
{
    /// <inheritdoc />
    public partial class frontendmigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CalculateFinalGradeResult",
                columns: table => new
                {
                    ResultUserId = table.Column<int>(type: "integer", nullable: false),
                    ResultSubjectId = table.Column<int>(type: "integer", nullable: false),
                    ExamWeightedAvg = table.Column<decimal>(type: "numeric", nullable: false),
                    AbsencePenalty = table.Column<decimal>(type: "numeric", nullable: false),
                    FinalGrade = table.Column<decimal>(type: "numeric", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "LecturerReportDto",
                columns: table => new
                {
                    OutLecturerName = table.Column<string>(type: "text", nullable: false),
                    OutTotalGrades = table.Column<int>(type: "integer", nullable: false),
                    OutAverageGrade = table.Column<decimal>(type: "numeric", nullable: false),
                    OutGlobalAverage = table.Column<decimal>(type: "numeric", nullable: false),
                    OutComparison = table.Column<string>(type: "text", nullable: false),
                    OutDifficultyVerdict = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "PredictedExamGrade",
                columns: table => new
                {
                    ResultUserId = table.Column<int>(type: "integer", nullable: false),
                    ResultTargetExamId = table.Column<int>(type: "integer", nullable: false),
                    PredictedGrade = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CalculateFinalGradeResult");

            migrationBuilder.DropTable(
                name: "LecturerReportDto");

            migrationBuilder.DropTable(
                name: "PredictedExamGrade");
        }
    }
}
