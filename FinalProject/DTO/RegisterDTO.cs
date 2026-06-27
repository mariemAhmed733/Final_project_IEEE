using FinalProject.Enums;
using System.ComponentModel.DataAnnotations;

namespace FinalProject.DTO
{
    public class RegisterDTO
    {
        [Required(ErrorMessage ="you Can not Regist without Name")]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;
        [Required(ErrorMessage = "you Can not Regist without Email")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage = "Can not Regist without Password")]
        public string PasswordHash { get; set; } = string.Empty;
        [Required(ErrorMessage = "Knowing your role is important")]
        public UserRoles Roles { get; set; }
    }
}
