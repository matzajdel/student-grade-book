using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data.dto;

namespace WebApplication1.Services
{
    public interface IExamService
    {
        Task<IEnumerable<ExamForStudentDto>> GetExamsBySubjectAndStudent(int studentId, int subjectId);
        Task<IEnumerable<ExamForLecturerDto>> GetCurrentExamsBySubjectId(int subjectId);
        Task<int> CreateExam(CreateExamDto examDto);
        Task UpdateExamGrades(int examId, IEnumerable<GradeUpdateDto> updates);
	}
}
