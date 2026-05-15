using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Username { get; set; }

        public string PasswordHash { get; set; } 

        [Required, StringLength(50)]
        public string Role { get; set; } = "User"; 

        [Required, EmailAddress]
        public string Email { get; set; }
    }
}
