using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data.dto;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("/api")]
    public class LecturerController : ControllerBase
    {
        private readonly ILecturerService _lecturerService;

        public LecturerController(ILecturerService lecturerService)
        {
            _lecturerService = lecturerService;
        }

        [HttpGet("lecturers/{lecturerId}/report")]
        public async Task<ActionResult<LecturerReportDto>> GetLecturerReport(int lecturerId)
        {
            var lecturerReport = await _lecturerService.GetLecturerReport(lecturerId);

            return Ok(lecturerReport);
        }
    }
}
