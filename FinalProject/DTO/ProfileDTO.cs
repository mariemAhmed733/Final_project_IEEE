using FinalProject.Enums;
using System.ComponentModel.DataAnnotations;

namespace FinalProject.DTO
{
    public class ProfileDTO
    {
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Roles { get; set; }
    }
}
