using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MyStore.Shared.DTO;
using MyStoreBL.Services.Abstraction;
using MyStoreDaL.Entites;

namespace MyStore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        // 🔹 Endpoint لجلب بيانات المستخدم الحالي
        [HttpGet("user-info")]
        public async Task<ActionResult<UserDto>> GetUserInfo()
        {
            var userDto = await _accountService.GetUserInfo(User); // نمرر User مباشرة
            if (userDto == null) return Unauthorized();
            return Ok(userDto);
        }

        // 🔹 Endpoint لتسجيل مستخدم جديد
        [HttpPost("register")]
        public async Task<ActionResult<UserDto>> Register([FromBody] RegisterDto registerDto)
        {
            var userDto = await _accountService.Register(registerDto);
            if (userDto == null) return BadRequest("Registration failed");
            return Ok(userDto);
        }

        // 🔹 Endpoint لتسجيل دخول مستخدم موجود
        [HttpPost("login")]
        public async Task<ActionResult<UserDto>> Login([FromBody] Login loginDto)
        {
            var userDto = await _accountService.Login(loginDto);
            if (userDto == null) return Unauthorized();
            return Ok(userDto);
        }
    }
}
