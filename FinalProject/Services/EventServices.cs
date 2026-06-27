using FinalProject.DTO;
using FinalProject.Interfaces;
using FinalProject.Model;
namespace FinalProject.Services
{
    public class EventServices : IEventServices
    {
        private readonly InterfaceUnitOfWork unitOfWork;
        public EventServices(InterfaceUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }
        public List<GetEventDTO> GetEvents(int page, int size)
        {
            var events = unitOfWork.Event.GetAll();
            List<GetEventDTO> getEvents = new List<GetEventDTO>();
            foreach (Event e in events)
            {
                var newevent = new GetEventDTO
                {
                    E_Id = e.E_Id,
                    Title = e.Title,
                    Description = e.Description,
                    Location = e.Location,
                    StartDate = e.StartDate,
                    EndDate = e.EndDate,
                    Statue = e.Statue.ToString()
                };
                getEvents.Add(newevent);
            }
            var result = getEvents.Skip((page - 1) * size).Take(size).ToList();

            return result;
        }

        public EventSessionDTO GetEventSession(Guid EventId)
        {
            var Es = unitOfWork.Event.GetByIdWithSession(EventId);
            if (Es == null) { return null; }
            var getEs = new EventSessionDTO
            {
                Id = Es.E_Id,
                Title = Es.Title,
                Description = Es.Description,
                Location = Es.Location,
                StartDate = Es.StartDate,
                EndDate = Es.EndDate,
                Statue = Es.Statue.ToString(),
                sessions = Es.sessions.Select(s => new GetSessionsDTO
                {
                    Id = s.S_Id,
                    Title = s.Title,
                    Description = s.Description,
                    StartTime = s.StartTime,
                    EndTime = s.EndTime,

                }).ToList()
            };
            return getEs;
        }

        public GetEventDTO AddEvent(CreateEventDTO eventDTO)
        {
            var NewEvent = new Event
            {
                Title = eventDTO.Title,
                Description = eventDTO.Description,
                Location = eventDTO.Location,
                StartDate = eventDTO.StartDate,
                EndDate = eventDTO.EndDate,
                Statue = eventDTO.Statue
            };
            unitOfWork.Event.Add(NewEvent);
            unitOfWork.SaveAll();
            var returnEvent = new GetEventDTO
            {
                Title = eventDTO.Title,
                Description = eventDTO.Description,
                Location = eventDTO.Location,
                StartDate = eventDTO.StartDate,
                EndDate = eventDTO.EndDate,
                Statue = eventDTO.Statue.ToString()
            };
            return returnEvent;
        }

        public GetEventDTO UpdatedEvent(Guid EventId, CreateEventDTO upDTO)
        {
            var result = unitOfWork.Event.GetById(EventId);
            if (result == null) { return null; }
            result.Title = upDTO.Title;
            result.Description = upDTO.Description;
            result.Location = upDTO.Location;
            result.StartDate = upDTO.StartDate;
            result.EndDate = upDTO.EndDate;
            result.Statue = upDTO.Statue;
            unitOfWork.SaveAll();
            var returnEvent = new GetEventDTO
            {
                Title = upDTO.Title,
                Description = upDTO.Description,
                Location = upDTO.Location,
                StartDate = upDTO.StartDate,
                EndDate = upDTO.EndDate,
                Statue = upDTO.Statue.ToString()
            };
            return returnEvent;
        }

        public bool DeleteEvent(Guid EventId)
        {
            var result = unitOfWork.Event.GetById(EventId);
            if (result == null) { return false; }
            unitOfWork.Event.Delete(result);
            unitOfWork.SaveAll();
            return true;

        }
    }
}
