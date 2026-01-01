using System;
    using System.ComponentModel.DataAnnotations;

    namespace HabitTracker.API.Models
    {
        public class User
        {
            // System-generated unique User ID
            [Key]
            public string UserId { get; set; } = Guid.NewGuid().ToString();

        public string Name { get; set; }
        public int Age { get; set; }


        // Email login (optional)
        public string? Email { get; set; }

            // Phone login (optional)
            public string? PhoneNumber { get; set; }

            // Encrypted password / OTP hash
            [Required]
            public string PasswordHash { get; set; }
        public string? PasswordResetToken { get; set; }
        public DateTime? PasswordResetTokenExpiry { get; set; }




        // Account created time
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        }
    }


