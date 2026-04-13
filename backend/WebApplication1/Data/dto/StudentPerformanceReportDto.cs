namespace WebApplication1.Data.dto
{
    public class StudentPerformanceReportDto
    {
        public int StudentId { get; set; }
        public decimal GlobalGPA { get; set; }
        public decimal TotalAttendancePercent { get; set; }
        public int ExamsPassed { get; set; }
        public int ExamsFailed { get; set; }
        public string Status { get; set; } = null!;
    }
}
