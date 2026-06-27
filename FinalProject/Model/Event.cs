using FinalProject.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace FinalProject.Model
{
    public class Event
    {
        [Key]
        public Guid E_Id { get; set; }
        [ForeignKey("OrganizedId")]
        [Required]
        public Guid OrganizedId {  get; set; }
        public User? User { get; set; }
        [Required]
        [MaxLength(200)]
        public string Title{ get; set; }=string.Empty;
      
        [MaxLength(500)]
        public string? Description { get; set; }
        [Required]
        public string Location { get; set; } = string.Empty;
        [Required]
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        [Required]
        public DateTime EndDate { get; set; }
        [Required]
        public EventStatues Statue { get; set; }
        public List<Session>sessions { get; set; } = new List<Session>();



    }
}
