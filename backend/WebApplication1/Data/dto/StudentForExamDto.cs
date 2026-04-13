namespace WebApplication1.Data.dto
{
    public class StudentForExamDto
    {
		public int StudentId { get; set; }
		public required string FirstName { get; set; }
		public required string LastName { get; set; }
		public decimal? Grade { get; set; }
	}
}
