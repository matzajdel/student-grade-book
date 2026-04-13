using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Data.dto;
using WebApplication1.Exceptions;

namespace WebApplication1.Services
{
    public class ClassService : IClassService
    {
        private readonly AddDbContext _dbContext;
        private readonly IMapper _mapper;
        public ClassService(AddDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ClassForLecturerDto>> GetClassesByLecturerId(int lecturerId)
        {
            var classDtos = await _dbContext.Classes
                .Where(c => c.Subject.LecturerId == lecturerId)
                .Select(c => new ClassForLecturerDto
                {
                    ClassId = c.ClassId,
                    ClassDate = c.ClassDate,
                    Subject = new SubjectDto
                    {
                        SubjectId = c.SubjectId,
                        SubjectName = c.Subject.SubjectName
                    }
                })
                .ToListAsync();

            if (!classDtos.Any())
            {
                var lecturer = _dbContext.Lecturers.FindAsync(lecturerId);
                if (lecturer == null)
                {
                    throw new ResourceNotFoundException("Group does not exists");
                }
            }

            return classDtos;
        }

        public async Task<IEnumerable<ClassForStudentDto>> GetCurrentClassesByStudentId(int studentId)
        {
            var classDtos = await _dbContext.Classes
                .Where(c => c.Group.Students.Any(s => s.StudentId == studentId))
                .Select(c => new ClassForStudentDto
                {
                    ClassId = c.ClassId,
                    ClassDate = c.ClassDate,
                    Subject = new SubjectDto
                    {
                        SubjectId = c.SubjectId,
                        SubjectName = c.Subject.SubjectName
                    },
                    IsPresent = c.Attendances
                        .Where(a => a.StudentId == studentId)
                        .Select(a => (bool?)a.IsPresent)
                        .FirstOrDefault()
                })
                .ToListAsync();

            if (!classDtos.Any())
            {
                var student = await _dbContext.Students.FindAsync(studentId);
                if (student == null)
                {
                    throw new ResourceNotFoundException("Student does not exist");
                }
            }

            return classDtos;
        }


        public async Task UpdateAttendances(int classId, IEnumerable<AttendanceUpdateDto> updates)
        {
            var _class = await _dbContext.Classes.FindAsync(classId);
            if (_class == null)
            {
                throw new ResourceNotFoundException("Class not found");
            }

            var existingAttendances = await _dbContext.Attendances
                .Where(a => a.ClassId == classId)
                .ToDictionaryAsync(a => a.StudentId);

            var classStudentIds = await _dbContext.Students
                .Where(s => s.Group.Classes.Any(c => c.ClassId == classId))
                .Select(s => s.StudentId)
                .ToListAsync();

            var attendancesToAdd = new List<Attendance>();

            foreach (var update in updates)
            {
                if (existingAttendances.TryGetValue(update.StudentId, out var attendance))
                {
                    attendance.IsPresent = update.IsPresent;
                }
                else
                {
                    if (classStudentIds.Contains(update.StudentId))
                    {
                        attendancesToAdd.Add(new Attendance
                        {
                            IsPresent = update.IsPresent,
                            StudentId = update.StudentId,
                            ClassId = classId
                        });
                    }
                }
            }

            if (attendancesToAdd.Any())
            {
                await _dbContext.Attendances.AddRangeAsync(attendancesToAdd);
            }

            await _dbContext.SaveChangesAsync();
        }

	}
}
