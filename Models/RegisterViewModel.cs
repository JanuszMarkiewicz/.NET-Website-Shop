using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class RegisterViewModel
    {
        [Required, StringLength(100, MinimumLength = 3)]
        [RegularExpression(@"^[A-Za-z0-9_]+$", ErrorMessage = "Nazwa użytkownika może zawierać tylko litery, cyfry i podkreślenia.")]
        public string Username { get; set; } = null!;

        [Required, EmailAddress]
        public string Email { get; set; } = null!;

        [Required, MinLength(4, ErrorMessage = "Hasło musi mieć minimum 4 znaki.")]
        public string Password { get; set; } = null!;
    }
}
