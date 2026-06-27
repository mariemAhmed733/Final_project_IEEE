namespace FinalProject.DTO
{
    public class newSessionDTO
    {
        public Guid id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }
        public int Room { get; set; }
    }
}
