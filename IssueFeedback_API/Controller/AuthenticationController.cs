using IssueFeedback_API.Data;
using IssueFeedback_API.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace IssueFeedback_API.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly IConfiguration _configuration;

        public AuthenticationController(ApplicationDBContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == loginDto.Email);

            if (user == null)
            {
                return Unauthorized(new { message = "Invalid email or password" });
            }

            if (user.PasswordHash != loginDto.Password)
            {
                return Unauthorized(new { message = "Invalid email or password" });
            }

            var token = GenerateToken(user);

            var fullName = $"{user.FirstName} {user.LastName}".Trim();
            if (string.IsNullOrEmpty(fullName)) fullName = "User";

            return Ok(new LoginResponseDto
            {
                Id = user.Id,
                Email = user.Email,
                Name = fullName,
                Role = user.Role ?? "Client",
                CompanyId = user.CompanyId,
                Token = token
            });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            try
            {
                var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == registerDto.Email);
                if (existingUser != null)
                {
                    return BadRequest(new { message = "Email already exists" });
                }

                int maxCompanyId = 1;
                var allUsers = await _context.Users.ToListAsync();
                if (allUsers.Any())
                {
                    var maxId = allUsers.Max(u => u.CompanyId);
                    maxCompanyId = maxId;
                }
                int newCompanyId = maxCompanyId + 1;

                var user = new User
                {
                    FirstName = registerDto.FirstName ?? "Unknown",
                    LastName = registerDto.LastName ?? "Unknown",
                    Email = registerDto.Email,
                    PasswordHash = registerDto.Password,
                    Role = "Client",
                    CompanyId = newCompanyId,
                    CreatedAt = DateTime.Now,
                    CreatedById = 1,
                    AutoCreateTasks = false,
                    PreventAutoCreateTask = false
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Registration successful", userId = user.Id });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Registration failed", error = ex.Message });
            }
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            Console.WriteLine($"收到重置请求: {dto.Email}");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

            Console.WriteLine($"找到用户: {user != null}");

            if (user == null)
            {
                return Ok(new { message = "If your email is registered, you will receive a reset link." });
            }

            var resetToken = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
            user.ResetToken = resetToken;
            user.ResetTokenExpiry = DateTime.Now.AddHours(1);
            await _context.SaveChangesAsync();

            Console.WriteLine($"Token 已保存: {resetToken}");

            return Ok(new { message = "If your email is registered, you will receive a reset link." });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            try
            {
                Console.WriteLine($"收到重置请求: {dto.Email}");

                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
                if (user == null)
                {
                    return BadRequest(new { message = "Invalid request" });
                }

                Console.WriteLine($"Token 对比: 数据库={user.ResetToken}, 传入={dto.Token}");

                if (user.ResetToken != dto.Token || user.ResetTokenExpiry < DateTime.Now)
                {
                    return BadRequest(new { message = "Invalid or expired token" });
                }

                user.PasswordHash = dto.NewPassword;
                user.ResetToken = null;
                user.ResetTokenExpiry = null;
                await _context.SaveChangesAsync();

                Console.WriteLine($"密码已重置: {dto.Email}");

                return Ok(new { message = "Password reset successfully" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"错误: {ex.Message}");
                Console.WriteLine($"详细: {ex.StackTrace}");
                return StatusCode(500, new { message = "Server error", error = ex.Message });
            }
        }

        private string GenerateToken(User user)
        {
            var userRole = (user.CompanyId == 1) ? "System7" : "Client";

            var fullName = $"{user.FirstName} {user.LastName}".Trim();
            if (string.IsNullOrEmpty(fullName)) fullName = "User";

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("userId", user.Id.ToString()),
                new Claim("companyId", user.CompanyId.ToString()),
                new Claim(ClaimTypes.Name, fullName),
                new Claim(ClaimTypes.Role, userRole)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("System7SecretKey1234567890123456"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: null,
                audience: null,
                claims: claims,
                expires: DateTime.Now.AddHours(24),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}