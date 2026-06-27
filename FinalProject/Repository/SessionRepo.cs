using FinalProject.Interfaces;
using FinalProject.Model;
using Microsoft.EntityFrameworkCore;
namespace FinalProject.Repository
{
    public class SessionRepo : ImplememtationRepo<Session>, ISessionRepo
    {
        private readonly SystemContext context;
        public SessionRepo(SystemContext context) : base(context)
        {
            this.context = context;
        }
        public List<Session> GetSessions(Guid eventid)
        {
            var reslut = context.Sessions.Where(s=>s.EventId == eventid).ToList();
            return reslut;
        }
        public List<Session> GetAllSpeakerSessions(Guid speakerid)
        {
            var result =context.Sessions.Where(s=>s.SpeakerId==speakerid).ToList();
            return result;
        }
    }
}
