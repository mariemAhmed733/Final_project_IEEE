using FinalProject.Enums;
using System.ComponentModel.DataAnnotations;

namespace FinalProject.DTO
{
    public class GetEventDTO
    {
        [Required]
        public Guid E_Id { get; set; }
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }
        [Required]
        public string Location { get; set; } = string.Empty;
        [Required]
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        [Required]
        public DateTime EndDate { get; set; }
        [Required]
        public string Statue { get; set; }
    }
}
