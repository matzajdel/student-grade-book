using WebApplication1.Data.dto;

namespace WebApplication1.Services
{
    public interface IExamGradeService
    {
		Task<IEnumerable<GradeHistogramDto>> GetExamGradeHistogram(int examId);

	}
}
