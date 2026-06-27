using FinalProject.Interfaces;
using FinalProject.Model;
using FinalProject.Repository;
namespace FinalProject.UnitOfWork
{
    public class ImplementationUnitOfWork: InterfaceUnitOfWork
    {
        private readonly SystemContext context;
        public IUserRepo User {  get; private set; }
        public IEventRepo Event { get; private set; }
        public ISessionRepo Session { get; private set; }
        public IRegistrationRepo Registration { get; private set; }
        public INotificationRepo Notification { get; private set; }
        public ImplementationUnitOfWork(SystemContext context)
        {
            this.context = context;
            User=new UserRepo(context);
            Event=new EventRepo(context);
            Session= new SessionRepo(context);
        }
        public void SaveAll()
        { 
         context.SaveChanges();
        }
    }
}
