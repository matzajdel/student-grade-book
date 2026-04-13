using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Data.dto;
using WebApplication1.Exceptions;

namespace WebApplication1.Services
{
    public class ExamService : IExamService
    {
        private readonly AddDbContext _dbContext;

        public ExamService(AddDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<ExamForStudentDto>> GetExamsBySubjectAndStudent(int studentId, int subjectId)
        {
            var examDtos = await _dbContext.Exams
                .Where(e => e.SubjectId == subjectId)
                .Where(e => e.Group.Students.Any(s => s.StudentId == studentId))
                .Select(e => new ExamForStudentDto
                {
                    ExamId = e.ExamId,
                    ExamDate = e.ExamDate,
                    Description = e.Description,
                    Weight = e.Weight,
                    Subject = new SubjectDto
                    {
                        SubjectId = e.Subject.SubjectId,
                        SubjectName = e.Subject.SubjectName
                    },
                    Grade = e.ExamGrades
                        .Where(eg => eg.StudentId == studentId)
                        .Select(eg => new ExamGradeDto
                        {
                            ExamGradeId = eg.ExamGradeId,
                            Grade = eg.Grade
                        })
                        .FirstOrDefault(),
                    ExamPrerequisites = e.ExamPrerequisites
                        .Select(ep => new ExamPrerequisiteDto
                        {
                            ExamPrerequisiteId = ep.ExamPrerequisiteId,
                            RequiredLevel = ep.RequiredLevel,
                            Subject = new SubjectDto
                            {
                                SubjectId = ep.Subject.SubjectId,
                                SubjectName = ep.Subject.SubjectName
                            }
                        })
                        .ToList(),
                })
                .ToListAsync();

            if (!examDtos.Any())
            {
                var student = await _dbContext.Students.FindAsync(studentId);
                if (student == null)
                {
                    throw new ResourceNotFoundException("Student does not exist");
                }
            }

			foreach (var exam in examDtos)
			{
				// Wywołujemy funkcję SQL jako oddzielne, niezależne zapytanie
				var predictionResult = await _dbContext.Set<PredictedExamGrade>()
					.FromSqlInterpolated($"SELECT * FROM public.predictexamgrade({studentId}, {exam.ExamId})")
					.ToListAsync();

				exam.PredictedGrade = (decimal)(predictionResult.FirstOrDefault()?.PredictedGrade);
			}

			return examDtos;
        }

        public async Task<IEnumerable<ExamForLecturerDto>> GetCurrentExamsBySubjectId(int subjectId)
        {
            var examDtos = await _dbContext.Exams
                .Where(e => e.SubjectId == subjectId)
                .Where(e => e.Subject.TermId == e.Group.Term.TermId)
                .Select(e => new ExamForLecturerDto
                {
                    ExamId = e.ExamId,
                    ExamDate = e.ExamDate,
                    Description = e.Description,
                    Weight = e.Weight,
                    Group = new GroupDto
                    {
                        GroupId = e.GroupId,
                        GroupName = e.Group.GroupName,
                        Term = new TermDto
                        {
                            TermId = e.Group.Term.TermId,
                            TermSymbol = e.Group.Term.TermSymbol
                        }
                    },
                    ExamPrerequisites = e.ExamPrerequisites
                        .Select(ep => new ExamPrerequisiteDto
                        {
                            ExamPrerequisiteId = ep.ExamPrerequisiteId,
                            RequiredLevel = ep.RequiredLevel,
                            Subject = new SubjectDto
                            {
                                SubjectId = ep.SubjectId,
                                SubjectName = ep.Subject.SubjectName
                            }
                        })
                        .ToList()
                })
                .ToListAsync();

            if (!examDtos.Any())
            {
                var subject = await _dbContext.Subjects.FindAsync(subjectId);
                if (subject == null)
                {
                    throw new ResourceNotFoundException("Subject does not exist");
                }
            }

            return examDtos;
        }

        public async Task<int> CreateExam(CreateExamDto examDto)
        {
            if (examDto.Weight <= 0 || examDto.Weight > 10)
            {
                throw new BusinessValidationException("Exam weight must be from [1, 10]");
            }
            
            var subject = await _dbContext.Subjects.FindAsync(examDto.SubjectId);
            if (subject == null)
            {
                throw new ResourceNotFoundException("Subject does not exist");
            }

            var groupId = await _dbContext.Groups
                .Where(g => g.Term.Subjects.Any(s => s.SubjectId == subject.SubjectId))
                .Select(g => g.GroupId)
                .FirstOrDefaultAsync();

            var exam = new Exam
            {
                ExamDate = examDto.ExamDate,
                Description = examDto?.Description,
                Weight = examDto.Weight,
                SubjectId = subject.SubjectId,
                GroupId = groupId
            };

            foreach(var ep in examDto.Prerequisites)
            {
                var examPrerequisite = new ExamPrerequisite
                {
                    RequiredLevel = ep.RequiredLevel,
                    SubjectId = ep.PrerequisiteSubjectId
                    // ExamID will be set by EF automatically
                };
                exam.ExamPrerequisites.Add(examPrerequisite);
            }

            await _dbContext.Exams.AddAsync(exam);
            await _dbContext.SaveChangesAsync();

            return exam.ExamId;
        }

        public async Task UpdateExamGrades(int examId, IEnumerable<GradeUpdateDto> updates)
        {
            var exam = await _dbContext.Exams.FindAsync(examId);
            if (exam == null)
            {
                throw new ResourceNotFoundException("Exam does not exist");
            }

			var authorizedStudentIds = await _dbContext.Students
		        .Where(s => s.Group.Exams.Any(e => e.ExamId == examId))
		        .Select(s => s.StudentId)
		        .ToHashSetAsync();
			if (!updates.All(u => authorizedStudentIds.Contains(u.StudentId)))
			{
				throw new BusinessValidationException("Próba wystawienia oceny studentowi, który nie jest zapisany na ten egzamin.");
			}


			var existingGrades = await _dbContext.ExamGrades
                .Where(eg => eg.ExamId == examId)
                .ToDictionaryAsync(eg => eg.StudentId);

            var gradesToAdd = new List<ExamGrade>();

            foreach (var update in updates)
            {
                if (existingGrades.TryGetValue(update.StudentId, out var existingGrade))
                {
                    existingGrade.Grade = update.Grade;
                }
                else
                {
                    gradesToAdd.Add(new ExamGrade
                    {
                        Grade = update.Grade,
                        ExamId = examId,
                        StudentId = update.StudentId
                    });
                }
            }

            if (gradesToAdd.Any())
            {
                await _dbContext.AddRangeAsync(gradesToAdd);
            }

            await _dbContext.SaveChangesAsync();
        }

	}
}
