using FinalProject.Interfaces;
using FinalProject.Model;

namespace FinalProject.Repository
{
    public class RegistrationRepo: ImplememtationRepo<Registrations>, IRegistrationRepo
    {
        private readonly SystemContext context;
        public RegistrationRepo(SystemContext context) : base(context)
        {
            this.context = context;
        }
      public bool  userHaveRegist(Guid Uid, Guid Rid)
      {
            var search=context.Registrations.Where(r=> r.UserId==Uid);
            if(search!=null)
                return true;
            return false;
      }
        public List<Registrations> Registrationslist(Guid Aid)
        {
            var res =context.Registrations.Where(r=>r.UserId==Aid).ToList();
            return res;
        }

        public List<Registrations> Listattendees(Guid Sid)
        {
            var list =context.Registrations.Where(r=>r.SessionId==Sid).ToList();
            return list;
        }


    }
}
