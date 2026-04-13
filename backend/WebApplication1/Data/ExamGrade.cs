namespace WebApplication1.Data
{
    public class ExamGrade
    {
        public int ExamGradeId { get; set; }
        public required decimal Grade { get; set; }

        public int ExamId { get; set; }
        public Exam Exam { get; set; } = null!;

        public int StudentId { get; set; }
        public Student Student { get; set; }

    }
}
