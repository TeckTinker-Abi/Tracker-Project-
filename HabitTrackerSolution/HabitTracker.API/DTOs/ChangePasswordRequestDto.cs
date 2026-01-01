using Microsoft.AspNetCore.Mvc;

namespace HabitTracker.API.DTOs
{
    public class ChangePasswordRequestDto
    {
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
    }

}
