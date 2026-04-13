namespace WebApplication1.Data.dto
{
    public class ExamForStudentDto
    {	
		public int ExamId { get; set; }
		public required DateTime ExamDate { get; set; }
		public string? Description { get; set; }
		public required decimal Weight { get; set; }

		public SubjectDto Subject { get; set; } = null!;

		public ExamGradeDto? Grade { get; set; }
		public ICollection<ExamPrerequisiteDto> ExamPrerequisites { get; set; } = new List<ExamPrerequisiteDto>();
		public decimal PredictedGrade { get; set; }
	}
}
