using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Data.dto;
using WebApplication1.Exceptions;

namespace WebApplication1.Services
{
    public class StudentService : IStudentService
    {
        private readonly AddDbContext _dbContext;
        public StudentService(AddDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<StudentPerformanceReportDto> GetStudentPerformanceReport(int studentId)
        {
            var report = await _dbContext.Set<StudentPerformanceReportDto>()
                .FromSqlInterpolated($"SELECT * FROM public.getstudentperformancereport({studentId})")
                .FirstOrDefaultAsync();

            if (report == null)
            {
                var student = await _dbContext.Students.FindAsync(studentId);
                if (student == null)
                {
                    throw new ResourceNotFoundException("Student does not exist");
                }
				throw new ResourceNotFoundException("Cannot generate student performacne report");
			}

            return report;
        }

		public async Task<IEnumerable<StudentForAttendanceDto>> GetStudentsByClassId(int classId)
		{
			var studentDtos = await _dbContext.Students
				.Where(s => s.Group.Classes.Any(c => c.ClassId == classId))
				.Select(s => new StudentForAttendanceDto
				{
					StudentId = s.StudentId,
					FirstName = s.FirstName,
					LastName = s.LastName,
					Email = s.Email,
					IsPresent = s.Attendances
						.Where(a => a.ClassId == classId)
						.Select(a => a.IsPresent)
						.FirstOrDefault()
				})
				.ToListAsync();

			if (!studentDtos.Any())
			{
				var _class = await _dbContext.Classes.FindAsync(classId);
				if (_class == null)
				{
					throw new ResourceNotFoundException("Class does not exist");
				}
			}

			return studentDtos;
		}

		public async Task<IEnumerable<StudentForExamDto>> GetStudentsByExamId(int examId)
		{
			var studentDtos = await _dbContext.Students
				.Where(s => s.Group.Exams.Any(e => e.ExamId == examId))
				.Select(s => new StudentForExamDto
				{
					StudentId = s.StudentId,
					FirstName = s.FirstName,
					LastName = s.LastName,
					Grade = s.ExamGrades
						.Where(eg => eg.ExamId == examId)
						.Select(eg => eg.Grade)
						.FirstOrDefault()
				})
				.ToListAsync();

			if (!studentDtos.Any())
			{
				var exam = await _dbContext.Exams.FindAsync(examId);
				if (exam == null)
				{
					throw new ResourceNotFoundException("Exam does not exist");
				}
			}

			return studentDtos;
		}

		public async Task<IEnumerable<StudentForExamDto>> GetStudentsBySubjectId(int subjectId)
		{
			var studentDtos = await _dbContext.Students
				.Where(stud => stud.Group.Term.Subjects.Any(sub => sub.SubjectId == subjectId))
				.Select(stud => new StudentForExamDto
				{
					StudentId = stud.StudentId,
					FirstName = stud.FirstName,
					LastName = stud.LastName,
					Grade = stud.FinalGrades
						.Where(fg => fg.SubjectId == subjectId)
						.Select(fg => fg.Grade)
						.FirstOrDefault()
				})
				.ToListAsync();

			if (!studentDtos.Any())
			{
				var subject = await _dbContext.Subjects.FindAsync(subjectId);
				if (subject == null)
				{
					throw new ResourceNotFoundException("Subject does not exist");
				}
			}

			return studentDtos;
		}
	}
}
