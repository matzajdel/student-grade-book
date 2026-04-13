namespace WebApplication1.Data
{
    public class Exam
    {
        public int ExamId { get; set; }
        public required DateTime ExamDate { get; set; }
        public string? Description { get; set; }
        public required decimal Weight { get; set; }

        public int SubjectId { get; set; }
        public Subject Subject { get; set; }

        public int GroupId { get; set; }
        public Group Group { get; set; } = null;

        public ICollection<ExamPrerequisite> ExamPrerequisites { get; set; } = new List<ExamPrerequisite>();
        public ICollection<ExamGrade> ExamGrades { get; set; } = new List<ExamGrade>();
    }
}
