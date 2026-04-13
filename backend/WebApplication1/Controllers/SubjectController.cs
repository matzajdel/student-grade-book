using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data.dto;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("/api")]
    public class SubjectController : ControllerBase
    {
        private readonly ISubjectService _subjectService;

        public SubjectController(ISubjectService subjectService)
        {
			_subjectService = subjectService;
        }

        [HttpGet("subjects")]
        public async Task<ActionResult<IEnumerable<SubjectDto>>> GetAllSubjects()
        {
            var subjects = await _subjectService.GetAllSubjects();

            return Ok(subjects);
        }

		[HttpGet("students/{studentId}/subjects")]
		public async Task<ActionResult<IEnumerable<SubjectDto>>> GetCurrentSubjectsByStudentId(int studentId) 
        {
            var subjects = await _subjectService.GetCurrentSubjectsByStudent(studentId);

            return Ok(subjects);
        }

        [HttpGet("lecturers/{lecturerId}/subjects")]
        public async Task<ActionResult<IEnumerable<SubjectDto>>> GetSubjectsByLecturerId(int lecturerId)
        {
            var subjects = await _subjectService.GetSubjectsByLecturerId(lecturerId);

            return Ok(subjects);

		}
    }
}
