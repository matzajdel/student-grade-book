namespace WebApplication1.Data
{
    public class Class
    {
        public int ClassId { get; set; }
        public DateTime ClassDate { get; set; }

        public int SubjectId { get; set; }
        public Subject Subject { get; set; } = null!;

        public int GroupId { get; set; }
        public Group Group { get; set; } = null!;

        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    }
}
