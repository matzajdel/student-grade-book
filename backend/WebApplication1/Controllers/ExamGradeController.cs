using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data.dto;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("/api")]
    public class ExamGradeController : ControllerBase
    {
        private readonly IExamGradeService _examGradeService;
        public ExamGradeController(IExamGradeService examGradeService)
        {
            _examGradeService = examGradeService;
        }

        [HttpGet("exams/{examId}/histogram")]
        public async Task<ActionResult<IEnumerable<GradeHistogramDto>>> GetExamGradeHistogram(int examId)
        {
            var histogram = await _examGradeService.GetExamGradeHistogram(examId);

            return Ok(histogram);
        }

	}
}
