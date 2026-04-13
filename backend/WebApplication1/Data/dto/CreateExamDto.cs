namespace WebApplication1.Data.dto
{
    public class CreateExamDto
    {
		public DateTime ExamDate { get; set; }
		public string? Description { get; set; }
		public decimal Weight { get; set; }
		public int SubjectId { get; set; }

		public ICollection<CreateExamPrerequisiteDto> Prerequisites { get; set; } = new List<CreateExamPrerequisiteDto>();
	}
}
