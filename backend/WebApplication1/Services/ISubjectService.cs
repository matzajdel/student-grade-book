using WebApplication1.Data.dto;

namespace WebApplication1.Services
{
    public interface ISubjectService
    {
        Task<IEnumerable<SubjectDto>> GetCurrentSubjectsByStudent(int studentId);
        Task<IEnumerable<SubjectDto>> GetSubjectsByLecturerId(int lecturerId);
        Task<IEnumerable<SubjectDto>> GetAllSubjects();
	}
}
