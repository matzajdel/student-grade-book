using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data.dto;
using WebApplication1.Exceptions;

namespace WebApplication1.Services
{
    public interface IStudentService
    {
        Task<StudentPerformanceReportDto> GetStudentPerformanceReport(int studentId);
		Task<IEnumerable<StudentForAttendanceDto>> GetStudentsByClassId(int classId);
		Task<IEnumerable<StudentForExamDto>> GetStudentsByExamId(int examId);
		Task<IEnumerable<StudentForExamDto>> GetStudentsBySubjectId(int subjectId);
	}
}
