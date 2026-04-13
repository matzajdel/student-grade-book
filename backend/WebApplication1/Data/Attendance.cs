namespace WebApplication1.Data
{
    public class Attendance
    {
        public int AttendanceId { get; set; }
        public bool? IsPresent { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        public int ClassId  { get; set; }
        public Class Class { get; set; } = null!;
    }
}
