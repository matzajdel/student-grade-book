using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data.dto;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("/api")]
    public class ExamController : ControllerBase
    {
        private readonly IExamService _examService;
        public ExamController(IExamService examService)
        {
            _examService = examService;
        }

        [HttpGet("students/{studentId}/subjects/{subjectId}/exams")]
        public async Task<ActionResult<IEnumerable<ExamForStudentDto>>> GetExamsBySubjectAndStudent(int studentId, int subjectId)
        {
            var exams = await _examService.GetExamsBySubjectAndStudent(studentId, subjectId);

            return Ok(exams);
        }

        [HttpGet("subjects/{subjectId}/exams")]
        public async Task<ActionResult<IEnumerable<ExamForLecturerDto>>> GetCurrentExamsBySubjectId(int subjectId)
        {
            var exams = await _examService.GetCurrentExamsBySubjectId(subjectId);

            return Ok(exams);
        }

        [HttpPost("exams")]
        public async Task<ActionResult<int>> CreateExam([FromBody] CreateExamDto examDto)
        {
            var examId = await _examService.CreateExam(examDto);
            var locationUri = new Uri($"/api/exams/{examId}", UriKind.Relative);

            return Created(locationUri, examId);
        }

        [HttpPut("exams/{examId}")]
        public async Task<ActionResult> UpdateExamGrades(
            [FromRoute] int examId,
            [FromBody] IEnumerable<GradeUpdateDto> dto
        )
        {
            await _examService.UpdateExamGrades(examId, dto);

            return NoContent();
        }

    }
}
