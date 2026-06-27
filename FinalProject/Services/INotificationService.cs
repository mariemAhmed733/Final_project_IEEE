using FinalProject.DTO;
namespace FinalProject.Interfaces
{
    public interface INotificationService
    {
        List<NotificationDTO> GetNotifications(string Email);
        bool read(ReadNotificationDTO readNotificationDTO);
        bool readAll(string Email);
    }
}
