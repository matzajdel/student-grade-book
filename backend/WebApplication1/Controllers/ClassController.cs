using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Data.dto;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("/api")]
    public class ClassController : ControllerBase
    {
        private readonly IClassService _classService;

        public ClassController(IClassService classService)
        {
            _classService = classService;
        }

        [HttpGet("lecturers/{lecturerId}/classes")]
        public async Task<ActionResult<IEnumerable<ClassForLecturerDto>>> GetClassesByLecturerId(int lecturerId)
        {
            var classes = await _classService.GetClassesByLecturerId(lecturerId);

            return Ok(classes);
        }

        [HttpGet("students/{studentId}/classes")]
        public async Task<ActionResult<IEnumerable<ClassForStudentDto>>> GetCurrentClassesByStudentId(int studentId)
        {
            var classes = await _classService.GetCurrentClassesByStudentId(studentId);

            return Ok(classes);
		}

        

        [HttpPut("classes/{classId}/attendances")]
        public async Task<IActionResult> UpdateAttendances(
            [FromRoute] int classId,
            [FromBody] IEnumerable<AttendanceUpdateDto> updates
        )
        {
            await _classService.UpdateAttendances(classId, updates);

            return NoContent();
        }
    }
}
