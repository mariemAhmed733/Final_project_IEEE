using FinalProject.Enums;
using FinalProject.Model;
using System.ComponentModel.DataAnnotations;

namespace FinalProject.DTO
{
    public class EventSessionDTO
    {
        [Required]
        public Guid Id { get; set; }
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
        public List<GetSessionsDTO> sessions { get; set; } = new List<GetSessionsDTO>();
    }
}
