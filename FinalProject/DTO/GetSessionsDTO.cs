using System.ComponentModel.DataAnnotations;

namespace FinalProject.DTO
{
    public class GetSessionsDTO
    {
        [Required]
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        [Required]
        public DateTime StartTime { get; set; }
        [Required]
        public DateTime EndTime { get; set; }
        [Required]
        public int Room { get; set; }
    }
}
