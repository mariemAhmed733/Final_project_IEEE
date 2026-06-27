using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject.Model
{
    public class Session
    {
        [Key]
        public Guid S_Id { get; set; }
        [ForeignKey("EventId")]
        [Required]
        public Guid EventId { get; set; }
        public Event? Event { get; set; }
        [ForeignKey("SpeakerId")]
        [Required]
        public Guid SpeakerId { get; set; }
        public User? User { get; set; }
        [Required]
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        [Required]
        public DateTime StartTime { get; set; }
        [Required]
        public DateTime EndTime { get; set; }
        [Required]
        public int Capacity { get; set; }
        [Required]
        public int RegistedCount { get; set; } = 0;
        [Required]
        public int Room {  get; set; }
        public List<Registrations>registrations { get; set; }= new List<Registrations>();

    }
}
