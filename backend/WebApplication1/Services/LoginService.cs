using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Data.dto;

namespace WebApplication1.Services
{
    public class LoginService : ILoginService
    {
        private readonly AddDbContext _dbContext;

        public LoginService(AddDbContext dbContext)
        {
			_dbContext = dbContext;    
        }

        public async Task<LoginResponseDto> LoginUser(LoginRequestDto request)
        {
            var student = await _dbContext.Students
                .FirstOrDefaultAsync(s => s.Email == request.Email && s.Password == request.Password);

            if (student == null)
            {
                return null;
            }

            return new LoginResponseDto
            {
                UserId = student.StudentId,
                Email = student.Email,
                FirstName = student.FirstName,
                LastName = student.LastName,
            };
        }

		public async Task<LoginResponseDto> LoginLecturer(LoginRequestDto request)
		{
			var lecturer = await _dbContext.Lecturers
				.FirstOrDefaultAsync(l => l.Email == request.Email && l.Password == request.Password);

			if (lecturer == null)
			{
				return null;
			}

			return new LoginResponseDto
			{
				UserId = lecturer.LecturerId,
				Email = lecturer.Email,
				FirstName = lecturer.FirstName,
				LastName = lecturer.LastName,
			};
		}
	}
}
