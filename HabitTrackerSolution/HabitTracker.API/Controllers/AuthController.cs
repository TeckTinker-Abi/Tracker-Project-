using BCrypt.Net;
using HabitTracker.API.Data;
using HabitTracker.API.DTOs;
using HabitTracker.API.Helpers;
using HabitTracker.API.Models;
using HabitTracker.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HabitTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly JwtTokenService _jwtService;

        public AuthController(ApplicationDbContext context, JwtTokenService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        // 🔹 REGISTER
        //[HttpPost("register")]
        //public async Task<IActionResult> Register(RegisterRequestDto request)
        //{
        //    if (string.IsNullOrEmpty(request.Email) && string.IsNullOrEmpty(request.PhoneNumber))
        //    {
        //        return BadRequest("Email or Phone number is required.");
        //    }

        //    bool userExists = await _context.Users.AnyAsync(u =>
        //        u.Email == request.Email || u.PhoneNumber == request.PhoneNumber);

        //    if (userExists)
        //    {
        //        return BadRequest("User already exists.");
        //    }

        //    var user = new User
        //    {
        //        Email = request.Email,
        //        PhoneNumber = request.PhoneNumber,
        //        PasswordHash = PasswordHelper.HashPassword(request.Password)
        //    };

        //    _context.Users.Add(user);
        //    await _context.SaveChangesAsync();

        //    var token = _jwtService.GenerateToken(user);


        //}

        //[HttpPost("register")]
        //public async Task<IActionResult> Register(RegisterRequestDto dto)
        //{
        //    if (string.IsNullOrWhiteSpace(dto.Email) ||
        //        string.IsNullOrWhiteSpace(dto.Password) ||
        //        string.IsNullOrWhiteSpace(dto.PhoneNumber))
        //        return BadRequest("All fields are required");

        //    var exists = await _context.Users.AnyAsync(u => u.Email == dto.Email);
        //    if (exists)
        //        return BadRequest("User already exists");

        //    var user = new User
        //    {
        //        Email = dto.Email,
        //        PhoneNumber = dto.PhoneNumber,
        //        PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        //    };

        //    _context.Users.Add(user);
        //    await _context.SaveChangesAsync();

        //    return Ok("Registration successful");

        //   // return Ok(new
        //    //{
        //      //  user.UserId,
        //        //Token = token
        //    //});
        //}


        //[HttpPost("register")]
        //public async Task<IActionResult> Register(RegisterRequestDto dto)
        //{
        //    var email = dto.Email.Trim().ToLower();
        //    var phone = dto.PhoneNumber.Trim();

        //    // ✅ 1. Correct email check
        //    var emailExists = await _context.Users
        //        .AnyAsync(u => u.Email.ToLower() == email);

        //    if (emailExists)
        //        return BadRequest("Email already exists");

        //    // ✅ 2. Optional phone check
        //    var phoneExists = await _context.Users
        //        .AnyAsync(u => u.PhoneNumber == phone);

        //    if (phoneExists)
        //        return BadRequest("Phone number already exists");

        //    // ✅ 3. Create user
        //    var user = new User
        //    {
        //        UserId = Guid.NewGuid().ToString(),
        //        Email = email,
        //        PhoneNumber = phone,
        //        PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
        //        CreatedAt = DateTime.UtcNow
        //    };

        //    _context.Users.Add(user);
        //    await _context.SaveChangesAsync();

        //    return Ok("Registration successful");
        //}

        //[HttpPost("register")]
        //public async Task<IActionResult> Register(RegisterRequestDto dto)
        //{
        //    // 🔍 Email exists check (CASE INSENSITIVE)




        //    var email = dto.Email.Trim().ToLower();
        //    var phone = dto.PhoneNumber.Trim();

        //      // ✅ 1. Correct email check
        //        var emailExists = await _context.Users
        //            .AnyAsync(u => u.Email.ToLower() == email);

        //    if (emailExists)
        //        return BadRequest("Email already exists");

        //    // ✅ 2. Optional phone check
        //    var phoneExists = await _context.Users
        //        .AnyAsync(u => u.PhoneNumber == phone);

        //    if (phoneExists)
        //        return BadRequest("Phone number already exists");
        //    var user = new User
        //    {
        //        UserId = Guid.NewGuid().ToString(),
        //        Email = dto.Email.Trim().ToLower(),
        //        PhoneNumber = dto.PhoneNumber,
        //        PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
        //        CreatedAt = DateTime.UtcNow
        //    };

        //    _context.Users.Add(user);
        //    await _context.SaveChangesAsync();

        //    // ✅ RETURN SIMPLE RESPONSE ONLY
        //    return Ok(new
        //    {
        //        success = true,
        //        message = "Registration successful"
        //    });
        //}

        //[HttpPost("register")]
        //public async Task<IActionResult> Register(RegisterRequestDto dto)
        //{
        //    if (dto == null)
        //        return BadRequest("Request body is null");

        //    if (string.IsNullOrWhiteSpace(dto.Email))
        //        return BadRequest("Email is required");

        //    if (string.IsNullOrWhiteSpace(dto.Password))
        //        return BadRequest("Password is required");

        //    if (string.IsNullOrWhiteSpace(dto.Name))
        //        return BadRequest("Name is required");

        //    if (dto.Age < 10 || dto.Age > 120)
        //        return BadRequest("Invalid age");


        //    var email = dto.Email?.Trim().ToLower();
        //    var phone = dto.PhoneNumber?.Trim();


        //    // ✅ Email exists check
        //    var emailExists = await _context.Users
        //        .AnyAsync(u => u.Email.ToLower() == email);

        //    if (emailExists)
        //        return BadRequest("Email already exists");

        //    // ✅ Phone exists check (ONLY IF PROVIDED)
        //    if (!string.IsNullOrEmpty(phone))
        //    {
        //        var phoneExists = await _context.Users
        //            .AnyAsync(u => u.PhoneNumber == phone);

        //        if (phoneExists)
        //            return BadRequest("Phone number already exists");
        //    }

        //    var user = new User
        //    {
        //        UserId = Guid.NewGuid().ToString(),
        //        Email = email,
        //        PhoneNumber = phone,
        //        Name = dto.Name,
        //        Age = dto.Age,
        //        PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
        //        CreatedAt = DateTime.UtcNow
        //    };

        //    _context.Users.Add(user);
        //    await _context.SaveChangesAsync();

        //    return Ok(new
        //    {
        //        success = true,
        //        message = "Registration successful"
        //    });
        //}

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto)
        {
            if (dto == null)
                return BadRequest("Request body is null");

            if (string.IsNullOrWhiteSpace(dto.Email))
                return BadRequest("Email is required");

            if (string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest("Password is required");

            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Name is required");

            if (dto.Age < 10 || dto.Age > 120)
                return BadRequest("Invalid age");

            var email = dto.Email.Trim().ToLower();
            var phone = dto.PhoneNumber?.Trim();

            // ✅ FIXED: NULL-safe email check
            var emailExists = await _context.Users
                .AnyAsync(u => u.Email != null && u.Email.ToLower() == email);

            if (emailExists)
                return BadRequest("Email already exists");

            // ✅ FIXED: NULL-safe phone check
            if (!string.IsNullOrEmpty(phone))
            {
                var phoneExists = await _context.Users
                    .AnyAsync(u => u.PhoneNumber != null && u.PhoneNumber == phone);

                if (phoneExists)
                    return BadRequest("Phone number already exists");
            }

            var user = new User
            {
                UserId = Guid.NewGuid().ToString(),
                Name = dto.Name.Trim(),
                Age = dto.Age,
                Email = email,
                PhoneNumber = phone,
                PasswordHash = PasswordHelper.HashPassword(dto.Password),
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Registration successful"
            });
        }




        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            if (request == null)
                return BadRequest("Invalid request body.");

            if (string.IsNullOrWhiteSpace(request.Identifier) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest("Email or phone number and password are required.");
            }

            var identifier = request.Identifier.Trim().ToLower();

            var user = await _context.Users.FirstOrDefaultAsync(u =>
                u.Email.ToLower() == identifier ||
                u.PhoneNumber == identifier
            );


            if (user == null)
                return Unauthorized("Invalid email/phone or password.");

            bool isPasswordValid = PasswordHelper.VerifyPassword(
                request.Password,
                user.PasswordHash
            );

            if (!isPasswordValid)
                return Unauthorized("Invalid email/phone or password.");

            var token = _jwtService.GenerateToken(user);

            return Ok(new
            {
                userId = user.UserId,
                token
            });
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
                return BadRequest("Email is required.");

            var email = dto.Email.Trim().ToLower();

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
                return Ok("If the email exists, a reset link has been sent.");

            user.PasswordResetToken = Guid.NewGuid().ToString();
            user.PasswordResetTokenExpiry = DateTime.UtcNow.AddMinutes(15);

            await _context.SaveChangesAsync();

            // 🔔 TODO: Send token via Email (SMTP)
            // For now (DEV):
            return Ok(new
            {
                message = "Password reset token generated.",
                resetToken = user.PasswordResetToken
            });
        }


        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Token) ||
                string.IsNullOrWhiteSpace(dto.NewPassword))
            {
                return BadRequest("Token and new password are required.");
            }

            var user = await _context.Users.FirstOrDefaultAsync(u =>
                u.PasswordResetToken == dto.Token &&
                u.PasswordResetTokenExpiry > DateTime.UtcNow
            );

            if (user == null)
                return BadRequest("Invalid or expired token.");

            user.PasswordHash = PasswordHelper.HashPassword(dto.NewPassword);
            user.PasswordResetToken = null;
            user.PasswordResetTokenExpiry = null;

            await _context.SaveChangesAsync();

            return Ok("Password reset successful.");
        }

        [Authorize]
        [Authorize]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequestDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized("Invalid token");

            var user = await _context.Users.FindAsync(userId);

            if (user == null)
                return Unauthorized("User not found");

            if (!PasswordHelper.VerifyPassword(dto.CurrentPassword, user.PasswordHash))
                return BadRequest("Current password is incorrect");

            user.PasswordHash = PasswordHelper.HashPassword(dto.NewPassword);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Password changed successfully" });
        }





        [Authorize]
        [HttpGet("secure-test")]
        public IActionResult secureTest()
        {
            return Ok("JWT working");
        }
    }
}
