namespace WebApplication1.Data
{
    public class Student
    {
		public int StudentId { get; set; }
		public required string FirstName { get; set; }
		public required string LastName { get; set; }
		public required string Email { get; set; }
		public required string Password { get; set; }

		public int GroupId { get; set; }
		public Group Group { get; set; } = null!;

		public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
		public ICollection<ExamGrade> ExamGrades { get; set; } = new List<ExamGrade>();
		public ICollection<FinalGrade> FinalGrades { get; set; } = new List<FinalGrade>();
	}
}