using FinalProject.Interfaces;
using FinalProject.Model;

namespace FinalProject.Repository
{
    public class NotificationRepo : ImplememtationRepo<Notification>, INotificationRepo
    {
        private readonly SystemContext context;
        public NotificationRepo(SystemContext context) : base(context)
        {
            this.context = context;
        }
        public List<Notification> GetUserInbox(string userEmail)
        {

            var res=context.Notifications.Where(n=>n.User.Email == userEmail).ToList();
            return res;
        }
    }
}
