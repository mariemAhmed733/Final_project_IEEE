using System.ComponentModel.DataAnnotations;
using FinalProject.Enums;
namespace FinalProject.Model
{
    public class User
    {
        [Key]
        public Guid U_Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        [Required]
        public UserRoles Roles { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public List<Event>events { get; set; }= new List<Event>();
        public List<Registrations> registrations { get; set; } = new List<Registrations>();
        public List<Notification> notifications { get; set; } = new List<Notification>();
        public List<Session> sessions { get; set; } = new List<Session>();

    }
}
