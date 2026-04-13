using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Data.dto;
using WebApplication1.Exceptions;

namespace WebApplication1.Services
{
    public class SubjectService : ISubjectService
    {
        private readonly AddDbContext _dbContext;
        private readonly IMapper _mapper;
        public SubjectService(AddDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SubjectDto>> GetAllSubjects()
        {
            var subjectDtos = await _dbContext.Subjects
                .Select(sub => new SubjectDto
                {
                    SubjectId = sub.SubjectId,
                    SubjectName = sub.SubjectName
                })
                .ToListAsync();

            return subjectDtos;
        }

        public async Task<IEnumerable<SubjectDto>> GetCurrentSubjectsByStudent(int studentId)
        {
            var studentTermId = await _dbContext.Students
                .Where(s => s.StudentId == studentId)
                .Select(s => s.Group.Term.TermId)
                .FirstOrDefaultAsync();

            if (studentTermId == 0)
            {
                throw new ResourceNotFoundException("Student does not exist or is not assigned to any term");
            }

            var subjectDtos = await _dbContext.Subjects
                .Where(s => s.TermId == studentTermId)
                .Select(s => new SubjectDto
                {
                    SubjectId = s.SubjectId,
                    SubjectName = s.SubjectName,
                    Lecturer = new LecturerDto
                    {
                        LecturerId = s.LecturerId,
                        FirstName = s.Lecturer.FirstName,
                        LastName = s.Lecturer.LastName,
                    },
                    Group = new GroupDto
                    {
                        GroupName = s.Term.Group.GroupName
                    }
                })
                .ToListAsync();

            return subjectDtos;
        }

        public async Task<IEnumerable<SubjectDto>> GetSubjectsByLecturerId(int lecturerId)
        {
            var subjectDtos = await _dbContext.Subjects
                .Where(s => s.LecturerId == lecturerId)
                .Select(s => new SubjectDto
                {
                    SubjectId = s.SubjectId,
                    SubjectName = s.SubjectName,

					Group = new GroupDto
					{
						GroupName = s.Term.Group.GroupName
					}
				})
                .ToListAsync();

            if (!subjectDtos.Any())
            {
                var lecturer = await _dbContext.Lecturers.FindAsync(lecturerId);
                if (lecturer == null)
                {
                    throw new ResourceNotFoundException("Lecturer does not exist");
				} 
            }

            return subjectDtos;
        }
	}
}
