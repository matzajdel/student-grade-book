using WebApplication1.Data.dto;

namespace WebApplication1.Services
{
    public interface ILoginService
    {
		Task<LoginResponseDto> LoginUser(LoginRequestDto request);
		Task<LoginResponseDto> LoginLecturer(LoginRequestDto request);
	}
}
