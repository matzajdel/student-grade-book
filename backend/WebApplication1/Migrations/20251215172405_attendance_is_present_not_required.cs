using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication1.Migrations
{
    /// <inheritdoc />
    public partial class attendance_is_present_not_required : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "IsPresent",
                table: "Attendances",
                type: "boolean",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.CreateTable(
                name: "GradeHistogramDto",
                columns: table => new
                {
                    Grade = table.Column<decimal>(type: "numeric", nullable: false),
                    StudentCount = table.Column<int>(type: "integer", nullable: false),
                    Percentage = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "StudentPerformanceReportDto",
                columns: table => new
                {
                    StudentId = table.Column<int>(type: "integer", nullable: false),
                    GlobalGPA = table.Column<decimal>(type: "numeric", nullable: false),
                    TotalAttendancePercent = table.Column<decimal>(type: "numeric", nullable: false),
                    ExamsPassed = table.Column<int>(type: "integer", nullable: false),
                    ExamsFailed = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GradeHistogramDto");

            migrationBuilder.DropTable(
                name: "StudentPerformanceReportDto");

            migrationBuilder.AlterColumn<bool>(
                name: "IsPresent",
                table: "Attendances",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldNullable: true);
        }
    }
}
