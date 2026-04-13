namespace WebApplication1.Data.dto
{
    public class StudentForAttendanceDto
    {
		public int StudentId { get; set; }
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public string Email { get; set; }
		public bool? IsPresent {  get; set; }
	}
}
