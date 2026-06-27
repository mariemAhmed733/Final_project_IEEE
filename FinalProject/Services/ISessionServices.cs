using FinalProject.DTO;

namespace FinalProject.Interfaces
{
    public interface ISessionServices
    {
        List<SessionEventIDDTO> GetSessions(Guid eventid);
        GetSessionsDTO GetSession(Guid id);
        newSessionDTO AddSessions(Guid eventid , CreateSessionDTO csdto);
        GetSessionsDTO UpdateSession(Guid Sessionid, GetSessionsDTO gsdto);
        bool DeleteSessions(Guid Sessionid);
        List<GetSessionsDTO> GetSpeakerSessions(Guid speakerid);

    }
}
