using WebApplication1.Data;
using WebApplication1.Data.dto;

namespace WebApplication1.Services
{
    public interface IClassService
    {
        Task<IEnumerable<ClassForLecturerDto>> GetClassesByLecturerId(int lecturerId);
        Task<IEnumerable<ClassForStudentDto>> GetCurrentClassesByStudentId(int studentId);
        Task UpdateAttendances(int classId, IEnumerable<AttendanceUpdateDto> updates);
	}
}
