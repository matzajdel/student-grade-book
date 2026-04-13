using Microsoft.EntityFrameworkCore;
using WebApplication1.Data.dto;

namespace WebApplication1.Data
{
    public class AddDbContext : DbContext
    {
        protected readonly IConfiguration Configuration;
        public AddDbContext(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(Configuration.GetConnectionString("WebApiDatabase"));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<GradeHistogramDto>().HasNoKey();
            modelBuilder.Entity<StudentPerformanceReportDto>().HasNoKey();
			modelBuilder.Entity<CalculateFinalGradeResult>().HasNoKey();
			modelBuilder.Entity<PredictedExamGrade>().HasNoKey();
            modelBuilder.Entity<LecturerReportDto>().HasNoKey();

			// 1. Konfiguracja relacji Jeden do Jeden (1:1)
			modelBuilder.Entity<Term>()
				.HasOne(t => t.Group)           // Term ma jedną Group
				.WithOne(g => g.Term)           // Group ma jeden Term
				.HasForeignKey<Term>(t => t.GroupId) // Klucz obcy (Term.GroupId) jest zdefiniowany w encji Term
				.IsRequired(false);             // Relacja jest opcjonalna (GroupId może być NULL)

			// EF Core automatycznie ustawi unikalny indeks (UNIQUE INDEX) na Term.GroupId,
			// co zagwarantuje, że tylko jeden Term może wskazywać na daną Group.
		}

		public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Class> Classes { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<ExamGrade> ExamGrades { get; set; }
        public DbSet<ExamPrerequisite> ExamPrerequisites { get; set; }
        public DbSet<FinalGrade> FinalGrades { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Lecturer> Lecturers { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Term> Terms { get; set; }
    }
}
