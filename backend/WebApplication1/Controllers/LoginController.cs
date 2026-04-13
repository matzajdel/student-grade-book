using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data.dto;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("/api")]
    public class LoginController : ControllerBase
    {
		private readonly ILoginService _loginService;

		public LoginController(ILoginService loginService)
		{
			_loginService = loginService;
		}

		[HttpPost("login/student")]
        public async Task<ActionResult<LoginResponseDto>> LoginStudent([FromBody] LoginRequestDto request)
        {
            var loginResponse = await _loginService.LoginUser(request);

            return Ok(loginResponse);
        }

		[HttpPost("login/lecturer")]
		public async Task<ActionResult<LoginResponseDto>> LoginLecturer([FromBody] LoginRequestDto request)
		{
			var loginResponse = await _loginService.LoginLecturer(request);

			return Ok(loginResponse);
		}
	}
}
