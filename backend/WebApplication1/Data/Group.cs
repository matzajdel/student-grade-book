namespace WebApplication1.Data
{
    public class Group
    {
        public int GroupId { get; set; }
        public required string GroupName { get; set; }

        public Term Term { get; set; } = null!;

        public ICollection<Class> Classes { get; set; } = new List<Class>();
        public ICollection<Exam> Exams { get; set; } = new List<Exam>();
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
