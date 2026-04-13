namespace WebApplication1.Data.dto
{
    public class ExamPrerequisiteDto
    {
		public int ExamPrerequisiteId { get; set; }
		public required int RequiredLevel { get; set; }
		public SubjectDto Subject { get; set; }
	}
}
