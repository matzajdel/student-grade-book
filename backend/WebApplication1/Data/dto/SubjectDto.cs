namespace WebApplication1.Data.dto
{
    public class SubjectDto
    {
		public int SubjectId { get; set; }
		public string SubjectName { get; set; }
		public LecturerDto Lecturer { get; set; }
		public GroupDto Group { get; set; }
	}
}
