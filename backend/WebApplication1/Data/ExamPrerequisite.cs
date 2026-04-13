namespace WebApplication1.Data
{
    public class ExamPrerequisite
    {
        public int ExamPrerequisiteId { get; set; }
        public required int RequiredLevel { get; set; }

        public int SubjectId { get; set; }
        public Subject Subject { get; set; } = null!;

        public int ExamId { get; set; }
        public Exam Exam { get; set; } = null!;


    }
}
