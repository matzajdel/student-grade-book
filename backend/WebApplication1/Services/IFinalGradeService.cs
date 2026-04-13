using WebApplication1.Data.dto;

namespace WebApplication1.Services
{
    public interface IFinalGradeService
    {
        Task<FinalGradeDto> GetFinalGradeByStudentAndSubject(int studentId, int subjectId);
        Task UpdateFinalGrades(int subjectId, IEnumerable<GradeUpdateDto> updates);
        Task<IEnumerable<FinalGradeDto>> GetCurrentFinalGradesBySubjectId(int subjectId);
	}
}
