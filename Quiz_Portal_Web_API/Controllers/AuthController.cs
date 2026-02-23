using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Quiz_Portal_Web_API.Models;
using System.Security.Claims;

namespace Quiz_Portal_Web_API.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
         private readonly QuizContext _context;
        public AuthController(QuizContext context)
        {
            _context = context;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = new Userinfo
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = "USER"
            };

            _context.Userinfos.Add(user);
            await _context.SaveChangesAsync();

            return Ok("User registered successfully");
        }

        [HttpGet("access-denied")]
        public IActionResult AccessDenied()
        {
            return StatusCode(403, "Forbidden: Admin access required");
        }


        [HttpPost("admin-register")]
        public async Task<IActionResult> AdminRegister(RegisterDto dto)
        {
            var admin = new Userinfo
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = "ADMIN"
            };

            _context.Userinfos.Add(admin);
            await _context.SaveChangesAsync();

            return Ok("Admin registered successfully");
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = _context.Userinfos.FirstOrDefault(u => u.Email == dto.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return Unauthorized("Invalid credentials");

            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };

            var identity = new ClaimsIdentity(claims, "Cookies");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("Cookies", principal);

            return Ok(new
            {
                message = "Login successful",
                role = user.Role
            });
        }

        //[HttpPost("login")]
        //public IActionResult Login([FromBody] LoginDto dto)
        //{
        //    var user = _context.Userinfos.FirstOrDefault(u => u.Email == dto.Email);

        //    if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        //        return Unauthorized("Invalid credentials");

        //    return Ok(new
        //    {
        //        userId = user.Id,
        //        username = user.Username,
        //        role = user.Role
        //    });
        //}






        //[Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("Cookies");
            return Ok("Logged out");
        }

    }

}
