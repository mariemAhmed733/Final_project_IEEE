using FinalProject.Model;

namespace FinalProject.Interfaces
{
    public interface INotificationRepo : InterfacesRepo<Notification>
    {
        List<Notification> GetUserInbox(string userEmail);
      
    }
}
