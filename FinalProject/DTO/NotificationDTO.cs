namespace FinalProject.DTO
{
    public class NotificationDTO
    {
        public Guid N_Id { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
    }
}
