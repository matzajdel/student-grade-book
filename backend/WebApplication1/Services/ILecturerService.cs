using WebApplication1.Data.dto;

namespace WebApplication1.Services
{
    public interface ILecturerService
    {
		Task<LecturerReportDto> GetLecturerReport(int lecturerId);
	}
}
