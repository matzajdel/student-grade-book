using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data.dto;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("/api")]
    public class FinalGradeController : ControllerBase
    {
        private readonly IFinalGradeService _finalGradeService;
        public FinalGradeController(IFinalGradeService finalGradeService)
        {
			_finalGradeService = finalGradeService;
		}

        [HttpGet("students/{studentId}/subjects/{subjectId}/final-grades")]
        public async Task<ActionResult<FinalGradeDto>> GetFinalGradeByStudentAndSubject(int studentId, int subjectId)
        {
            var finalGrade = await _finalGradeService.GetFinalGradeByStudentAndSubject(studentId, subjectId);

            return Ok(finalGrade);
        }

        [HttpGet("subjects/{subjectId}/final-grades")]
		public async Task<ActionResult<IEnumerable<FinalGradeDto>>> GetCurrentFinalGradesBySubjectId(int subjectId)
        {
            var finalGrades = await _finalGradeService.GetCurrentFinalGradesBySubjectId(subjectId);

            return Ok(finalGrades);
        }


		[HttpPut("subjects/{subjectId}/final-grades")]
        public async Task<ActionResult> UpdateFinalGrades(
            int subjectId,
            [FromBody] IEnumerable<GradeUpdateDto> updates
        )
        {
            await _finalGradeService.UpdateFinalGrades(subjectId, updates);

            return NoContent();
        }
    }
}
