using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Data.dto;
using WebApplication1.Exceptions;

namespace WebApplication1.Services
{
    public class FinalGradeService : IFinalGradeService
    {
        private readonly AddDbContext _dbContext;
        public FinalGradeService(AddDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<FinalGradeDto> GetFinalGradeByStudentAndSubject(int studentId, int subjectId)
		{
            var finalGradeDto = await _dbContext.FinalGrades
                .Where(fg => fg.StudentId == studentId)
                .Where(fg => fg.SubjectId == subjectId)
                .Select(fg => new FinalGradeDto
                {
                    Grade = fg.Grade,
                    Status = "ASSIGNED"
                })
                .FirstOrDefaultAsync();

            if (finalGradeDto != null)
            {
                return finalGradeDto;
            }
            else
            {
				var predictedFinalGradeSqlResult = await _dbContext.Set<CalculateFinalGradeResult>()
                    .FromSqlInterpolated($"SELECT * FROM public.calculatefinalgrade({studentId},{subjectId})")
                    .FirstOrDefaultAsync();

				var predictedGradeDto = new FinalGradeDto
				{
					Status = "PREDICTED",
                    Grade = predictedFinalGradeSqlResult.FinalGrade
				};

				if (predictedFinalGradeSqlResult.ExamWeightedAvg == 0)
				{
                    predictedGradeDto.Grade = null;
				}

                return predictedGradeDto;
            }
		}

        public async Task<IEnumerable<FinalGradeDto>> GetCurrentFinalGradesBySubjectId(int subjectId)
        {
            var finalGradeDtos = await _dbContext.Students
		        .Where(s => s.Group.Term.Subjects.Any(sub => sub.SubjectId == subjectId))
		        .Select(s => new FinalGradeDto
		        {
			        StudentId = s.StudentId,
                    FirstName = s.FirstName,
                    LastName = s.LastName,
			        Grade = s.FinalGrades
					         .Where(fg => fg.SubjectId == subjectId)
					         .Select(fg => fg.Grade)
					         .FirstOrDefault()
		        })
		        .ToListAsync();

			return finalGradeDtos;
        }

        public async Task UpdateFinalGrades(int subjectId, IEnumerable<GradeUpdateDto> updates)
        {
            // Authorised Student Ids check
            var authorizedStudentIds = await _dbContext.Students
                .Where(stud => stud.Group.Term.Subjects.Any(sub => sub.SubjectId == subjectId))
                .Select(stud => stud.StudentId)
                .ToListAsync();
            
            var existingGrades = await _dbContext.FinalGrades
                .Where(fg => fg.SubjectId == subjectId)
                .ToDictionaryAsync(fg => fg.StudentId);

            var gradesToAdd = new List<FinalGrade>();

            foreach (var update in updates)
            {
				if (!authorizedStudentIds.Contains(update.StudentId))
				{
					throw new BusinessValidationException(
						$"Student o ID {update.StudentId} nie jest przypisany do żadnej grupy realizującej przedmiot o ID {subjectId}."
                    );
				}

				if (existingGrades.TryGetValue(update.StudentId, out var existingGrade))
                {
                    existingGrade.Grade = (decimal)update.Grade;
                }
                else
                {
                    gradesToAdd.Add(new FinalGrade
                    {
                        Grade = update.Grade,
                        CalculatedAt = DateTime.UtcNow,
                        StudentId = update.StudentId,
                        SubjectId = subjectId
                    });
                }
            }

            if (gradesToAdd.Any())
            {
                await _dbContext.FinalGrades.AddRangeAsync(gradesToAdd);
            }

            await _dbContext.SaveChangesAsync();
		}
	}
}
