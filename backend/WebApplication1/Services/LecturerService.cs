using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Data.dto;
using WebApplication1.Exceptions;

namespace WebApplication1.Services
{
    public class LecturerService : ILecturerService
    {
        private readonly AddDbContext _dbContext;
        public LecturerService(AddDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<LecturerReportDto> GetLecturerReport(int lecturerId)
        {
            var lecturerReport = await _dbContext.Set<LecturerReportDto>()
                .FromSqlInterpolated($"SELECT * FROM public.EvaluateLecturerDifficulty({lecturerId})")
                .FirstOrDefaultAsync();

            if (lecturerReport == null)
            {
                var lecturer = await _dbContext.Lecturers.FindAsync(lecturerId);
                if (lecturer == null)
                {
                    throw new ResourceNotFoundException("Lecturer does not exist");
                }    
            }

            
            return lecturerReport;
        }
    }
}
