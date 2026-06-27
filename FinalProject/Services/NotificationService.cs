using FinalProject.DTO;
using FinalProject.Interfaces;

namespace FinalProject.Services
{
    public class NotificationService : INotificationService
    {
        private readonly InterfaceUnitOfWork unitOfWork;
        public NotificationService(InterfaceUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }
        public List<NotificationDTO> GetNotifications(string Email)
        {
            var res = unitOfWork.Notification.GetUserInbox(Email);
            if (res == null) { return null; }
            var list = new List<NotificationDTO>();
            foreach (var notification in res)
            {
                var notificationDTO = new NotificationDTO();
                notificationDTO.N_Id=notification.N_Id;
                notificationDTO.Message=notification.Message;
                notification.SentAt=notification.SentAt;
                list.Add(notificationDTO);
            }
            return list;
        }

        public bool read(ReadNotificationDTO readNotificationDTO)
        {
            var res = unitOfWork.Notification.GetById(readNotificationDTO.Id);
            if (res == null) { return false; }
            res.IsRead = true;  
            unitOfWork.SaveAll();
            return true;

        }
        public bool readAll(string Email)
        {
            var list = unitOfWork.Notification.GetUserInbox(Email);
            if (list == null) { return false; }
            foreach (var notification in list)
            {
                notification.IsRead = true;
            }
            unitOfWork.SaveAll();
            return true;
        }
    }
}
