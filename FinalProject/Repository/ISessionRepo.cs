using FinalProject.Model;

namespace FinalProject.Interfaces
{
    public interface ISessionRepo : InterfacesRepo<Session>
    {
        List<Session> GetSessions(Guid Eventid);
        List<Session> GetAllSpeakerSessions(Guid speakerid);
    }
}
