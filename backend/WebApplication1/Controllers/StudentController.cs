using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data.dto;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("/api")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;
        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet("students/{studentId}/report")]
        public async Task<ActionResult<StudentPerformanceReportDto>> GetStudentPerformanceReport(int studentId)
        {
            var report = await _studentService.GetStudentPerformanceReport(studentId);

            return Ok(report);
        }

		[HttpGet("classes/{classId}/students")]
		public async Task<ActionResult<IEnumerable<StudentForAttendanceDto>>> GetStudentsByClassId(int classId)
		{
			var students = await _studentService.GetStudentsByClassId(classId);

			return Ok(students);
		}

        [HttpGet("exams/{examId}/students")]
        public async Task<ActionResult<IEnumerable<StudentForExamDto>>> GetStudentsByExamId(int examId)
        {
            var students = await _studentService.GetStudentsByExamId(examId);

            return Ok(students);
        }

        [HttpGet("subjects/{subjectId}/students")]
        public async Task<ActionResult<IEnumerable<StudentForExamDto>>> GetStudentsBySubjectId(int subjectId)
        {
            var students = await _studentService.GetStudentsBySubjectId(subjectId);

            return Ok(students);
        }
	}
}
