namespace WebApplication1.Data
{
    public class CalculateFinalGradeResult
    {
        public int ResultUserId { get; set; }
        public int ResultSubjectId { get; set; }
        public decimal ExamWeightedAvg { get; set; }
        public decimal AbsencePenalty { get; set; }
        public decimal? FinalGrade { get; set; }
	}
}
