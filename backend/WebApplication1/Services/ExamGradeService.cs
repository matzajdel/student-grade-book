using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Data.dto;
using WebApplication1.Exceptions;

namespace WebApplication1.Services
{
    public class ExamGradeService : IExamGradeService
    {
        private readonly AddDbContext _dbContext;
        public ExamGradeService(AddDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<GradeHistogramDto>> GetExamGradeHistogram(int examId)
        {
            var histogram = await _dbContext.Set<GradeHistogramDto>()
                .FromSqlInterpolated($"SELECT * FROM public.getexamgradehistogram({examId})")
                .ToListAsync();

            if (!histogram.Any())
            {
                var exam = await _dbContext.Exams.FindAsync(examId);
                if (exam == null)
                {
                    throw new ResourceNotFoundException("Exam does not exist");
                }
            }

            return histogram;
        }
	}
}
