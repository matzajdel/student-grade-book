namespace WebApplication1.Data.dto
{
    public class ExamForLecturerDto
    {
		public int ExamId { get; set; }
		public required DateTime ExamDate { get; set; }
		public string? Description { get; set; }
		public required decimal Weight { get; set; }

		public GroupDto Group { get; set; } = null!;

		public ICollection<ExamPrerequisiteDto> ExamPrerequisites { get; set; } = new List<ExamPrerequisiteDto>();
	}
}
