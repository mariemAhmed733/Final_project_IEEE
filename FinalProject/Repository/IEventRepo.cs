using FinalProject.Model;
namespace FinalProject.Interfaces
{
    public interface IEventRepo :InterfacesRepo<Event> 
    {
        Event GetByIdWithSession(Guid eventId);
    }
}
