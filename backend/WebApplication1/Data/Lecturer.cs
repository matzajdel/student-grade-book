namespace WebApplication1.Data
{
    public class Lecturer
    {
        public int LecturerId { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }

        public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
    }
}
