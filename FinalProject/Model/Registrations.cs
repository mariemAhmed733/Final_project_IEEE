using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject.Model
{
    public class Registrations
    {
        [Key] 
        public Guid R_Id { get; set; }
        [ForeignKey("UserId")]
        [Required]
        public Guid UserId { get; set; }
        public User ?User { get; set; }
        [ForeignKey("SessionId")]
        [Required]
        public Guid SessionId { get; set; }
        public Session? Session { get; set; }
        [Required]
        public DateTime RegistedAt { get; set; }= DateTime.UtcNow;
        [Required]
        public bool IsCancelled { get; set; } = false;
    }
}
