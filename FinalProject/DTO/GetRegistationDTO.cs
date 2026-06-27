namespace FinalProject.DTO
{
    public class GetRegistationDTO
    {
        public Guid R_Id { get; set; }
        public Guid UserId { get; set; }
        public Guid SessionId { get; set; }
        public DateTime RegistedAt { get; set; } = DateTime.UtcNow;
    }
}
