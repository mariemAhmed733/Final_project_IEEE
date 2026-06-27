using System.ComponentModel.DataAnnotations;

namespace FinalProject.DTO
{
    public class CreateSessionDTO
    {
       
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime StartTime { get; set; }
     
        public DateTime EndTime { get; set; }
        public int Room { get; set; }
        public Guid EventId { get; set; }
    }
}
