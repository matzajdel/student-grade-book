namespace WebApplication1.Data
{
    public class Subject
    {
        public int SubjectId { get; set; }
        public required string SubjectName { get; set; }

        public int LecturerId { get; set; }
        public Lecturer Lecturer { get; set; } = null!;
        
        public int TermId { get; set; }
        public Term Term { get; set; } = null!;


        public ICollection<Class> Classes { get; set; } = new List<Class>();
        public ICollection<Exam> Exams { get; set; } = new List<Exam>();
        public ICollection<FinalGrade> FinalGrades { get; set; } = new List<FinalGrade>();
    }
}
