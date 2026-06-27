using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject.Model
{
    public class Notification
    {
        [Key]
        public Guid N_Id { get; set; }
        [ForeignKey("UserId")]
        [Required]
        public Guid UserId { get; set; }
        public User ?User { get; set; }
        [Required]
        [MaxLength(500)]
        public string Message { get; set; }=string.Empty;
        [Required]
        public string Type { get; set; } = string.Empty;
        [Required]
        public bool IsRead { get; set; } = false;
        [Required]
        public DateTime SentAt { get; set; }= DateTime.UtcNow;


    }
}
