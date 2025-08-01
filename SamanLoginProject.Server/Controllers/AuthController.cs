using SamanLoginProject.Server.Contracts;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using SamanLoginProject.Server.Domain.Users;
using SamanLoginProject.Server.Contracts.Dtos;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using SamanLoginProject.Server.Contracts.Interfaces;

namespace SamanLoginProject.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("AllowSpecificOrigin")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IUserService _userService;

        public AuthController(IAuthService authService,IUserService userService)
        {
            _authService = authService;
            _userService = userService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto login)
        {
            var result = _authService.Authenticate(login);
            if (!result.IsSuccessful)
                return Unauthorized(new { message = "نام کاربری یا رمز عبور اشتباه می باشد." });

            return Ok(new { token = result.Token });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            await _userService.InsertUser(dto);
            return  Ok() ;
        }

        [Authorize]
        [HttpGet("profile")]
        public ProfileDto Get()
        {
            var username = User.Identity?.Name; // همون ClaimTypes.Name
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return _userService.GetUserProfileByUserName(username);

        }
    }
}
