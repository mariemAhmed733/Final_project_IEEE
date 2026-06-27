namespace FinalProject.Interfaces
{
    public interface InterfaceUnitOfWork
    {
        IUserRepo  User {get;}
        IEventRepo Event {get;}
        ISessionRepo Session {get;}
        IRegistrationRepo Registration {get;}
        INotificationRepo Notification {get;}
        void SaveAll();
    }
}
