namespace WebApplication1.Data.dto
{
    public class GroupDto
    {
		public int GroupId { get; set; }
		public required string GroupName { get; set; }

		public TermDto Term { get; set; } = null!;
	}
}
