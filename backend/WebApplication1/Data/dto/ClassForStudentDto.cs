namespace WebApplication1.Data.dto
{
    public class ClassForStudentDto
    {
		public int ClassId { get; set; }
		public DateTime ClassDate { get; set; }

		public SubjectDto Subject { get; set; } = null!;
		public bool? IsPresent { get; set; }
	}
}
