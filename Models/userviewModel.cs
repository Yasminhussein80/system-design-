using System.ComponentModel.DataAnnotations;

namespace myproject.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Email required")]
        [EmailAddress]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Password required")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string? ConfirmPassword { get; set; }
    }
}
