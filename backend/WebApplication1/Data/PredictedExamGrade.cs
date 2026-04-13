namespace WebApplication1.Data
{
    public class PredictedExamGrade
    {
        public int ResultUserId { get; set; }
        public int ResultTargetExamId { get; set; }
        public decimal PredictedGrade { get; set; }
    }
}
