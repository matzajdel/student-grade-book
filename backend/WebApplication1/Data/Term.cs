namespace WebApplication1.Data
{
    public class Term
    {
        public int TermId { get; set; }
        public string TermSymbol { get; set; }

        public int? GroupId { get; set; }
        public Group? Group { get; set; } 

        public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
        //public ICollection<Group> Groups { get; set; } = new List<Group>();
    }
}
