namespace WebApplication1.Data
{
    public class FinalGrade
    {
        public int FinalGradeId { get; set; }
        public required decimal Grade {  get; set; }
        public DateTime? CalculatedAt { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; }

        public int SubjectId { get; set; }
        public Subject Subject { get; set; }

    }
}
