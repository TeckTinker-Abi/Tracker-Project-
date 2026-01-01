using Microsoft.AspNetCore.Mvc;

namespace HabitTracker.API.DTOs
{
    public class ResetPasswordRequestDto
    {
        public string Token { get; set; }
        public string NewPassword { get; set; }
    }

}
