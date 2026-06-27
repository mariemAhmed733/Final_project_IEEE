using FinalProject.DTO;
using FinalProject.Model;
namespace FinalProject.Interfaces
{
    public interface IEventServices
    {
        List<GetEventDTO> GetEvents(int page, int size);
        EventSessionDTO GetEventSession(Guid EventId);
        bool DeleteEvent(Guid EventId);
        GetEventDTO UpdatedEvent(Guid EventId,CreateEventDTO upDTO);
        GetEventDTO AddEvent(CreateEventDTO eventDTO);

        
    }
}
