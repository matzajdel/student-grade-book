namespace WebApplication1.Data.dto
{
    public class LecturerReportDto
    {
        public string OutLecturerName { get; set; }
        public int OutTotalGrades { get; set; }
        public decimal OutAverageGrade { get; set; }
        public decimal OutGlobalAverage {  get; set; }
        public string OutComparison { get; set; }
        public string OutDifficultyVerdict { get; set; }
    }
}
