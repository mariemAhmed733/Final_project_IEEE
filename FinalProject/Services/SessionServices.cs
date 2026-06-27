using FinalProject.DTO;
using FinalProject.Interfaces;
using FinalProject.Model;
namespace FinalProject.Services
{
    public class SessionServices:ISessionServices
    {

        private readonly InterfaceUnitOfWork unitOfWork;
        public SessionServices(InterfaceUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public List<SessionEventIDDTO> GetSessions(Guid eventid)
        {
            var searchevent = unitOfWork.Event.GetById(eventid);
            if (searchevent == null)
            {
                return null;
            }
            List< SessionEventIDDTO > list = new List< SessionEventIDDTO >();
            var sessionss =unitOfWork.Session.GetSessions(eventid);
            foreach(var s in sessionss)
            {
                var sessiondto = new SessionEventIDDTO();
                sessiondto.SessionID = s.S_Id;
                sessiondto.SessionName = s.Title;
                list.Add(sessiondto);
            }
            return list;    
        }

        public GetSessionsDTO GetSession(Guid id)
        {
            var session = unitOfWork.Session.GetById(id);
            if (session == null)
                return null;
            var stdo = new GetSessionsDTO
            {
                Id=session.S_Id,
                Title = session.Title,
                Description=session.Description,
                StartTime=session.StartTime,
                EndTime = session.EndTime,
                Room = session.Room

            };
            return stdo;
        }
        public newSessionDTO AddSessions(Guid eventid, CreateSessionDTO csdto)
        {
            var search =unitOfWork.Event.GetById(eventid);
            if (search == null)
                return null;
            var newSession = new Session
            {
                Title=csdto.Name,
                Description=csdto.Description,
                StartTime=csdto.StartTime,
                EndTime=csdto.EndTime,
                Room=csdto.Room,
                EventId=eventid
            };
            unitOfWork.Session.Add(newSession);
            unitOfWork.SaveAll();
            var result = new newSessionDTO
            {
                id = newSession.S_Id,
                Name = newSession.Title,
                Description = newSession.Description,
                StartTime = newSession.StartTime,
                EndTime = newSession.EndTime,
                Room = newSession.Room,
            };
            return result;
        }
        public GetSessionsDTO UpdateSession(Guid Sessionid, GetSessionsDTO gsdto)
        {
            var search=unitOfWork.Session.GetById(Sessionid);
            if (search == null)
                return null;
           search.Title=gsdto.Title;
            search.Description=gsdto.Description;
            search.StartTime=gsdto.StartTime;
            search.EndTime=gsdto.EndTime;
            search.Room=gsdto.Room;
            unitOfWork.SaveAll();
            var result = new GetSessionsDTO {
                Title = gsdto.Title,
            Description=gsdto.Description,
            StartTime=gsdto.StartTime,
            EndTime=gsdto.EndTime,
            Room=gsdto.Room
            };
            return result;
        }
        public  bool DeleteSessions(Guid Sessionid)
        {
            var searsh = unitOfWork.Session.GetById(Sessionid);
            if (searsh == null)
                return false;
            unitOfWork.Session.Delete(searsh);
            unitOfWork.SaveAll();
            return true;
        }
        public List<GetSessionsDTO> GetSpeakerSessions(Guid speakerid)
        {
            var how =unitOfWork.User.GetById(speakerid);
            if (how == null)
            {
                return null;
            }
            if((int)how.Roles != 1)
            {
                return null;
            }
            List<GetSessionsDTO>list = new List<GetSessionsDTO>();
            var result =unitOfWork.Session.GetAllSpeakerSessions(speakerid);
            
            foreach (var session in result)
            {
                var sessions = new GetSessionsDTO
                {
                    Id = session.S_Id,
                    Title = session.Title,
                    Description = session.Description,
                    StartTime = session.StartTime,
                    EndTime = session.EndTime,
                    Room = session.Room
                };
                list.Add(sessions);
            }
            return list;
        }    
    }
}
