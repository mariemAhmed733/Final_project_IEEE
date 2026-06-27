namespace FinalProject.DTO
{
    public class CancelledRegistDTO
    {
        public Guid RegistId { get; set; }
        public Guid AttendeeId { get; set; }
        public bool IsCancelled { get; set; }
    }
}
