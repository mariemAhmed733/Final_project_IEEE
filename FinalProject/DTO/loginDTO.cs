using System.ComponentModel.DataAnnotations;

namespace FinalProject.DTO
{
    public class loginDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
