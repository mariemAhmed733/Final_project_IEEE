using FinalProject.Enums;
using System.ComponentModel.DataAnnotations;

namespace FinalProject.DTO
{
    public class CreateEventDTO
    {
        
        [Required(ErrorMessage = "you Can not Created Event without Titel")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }
        [Required(ErrorMessage = "Location is null")]
        public string Location { get; set; } = string.Empty;
        [Required(ErrorMessage = "Enter start Date")]
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        [Required(ErrorMessage = "Enter End Date")]
        public DateTime EndDate { get; set; }
        [Required(ErrorMessage = "Enter Event Statue")]
        public EventStatues Statue { get; set; }
    }
}
