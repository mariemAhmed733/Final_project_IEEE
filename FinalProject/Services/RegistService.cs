using FinalProject.DTO;
using FinalProject.Interfaces;
using FinalProject.Model;

namespace FinalProject.Services
{
    public class RegistService : IRegisteService
    {
        private readonly InterfaceUnitOfWork unitOfWork;
        public RegistService(InterfaceUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }
        public bool regist(Guid sessionId, PostRegisDTOt prg)
        {
            var search = unitOfWork.Session.GetById(sessionId);
            if (search == null) { return false; }
            var newRegist = new Registrations
            {
                UserId = prg.A_Id,
                SessionId = sessionId,
                IsCancelled = prg.IsCancelled,

            };
            search.RegistedCount++;
            return true;

        }

        public bool Cancelled(CancelledRegistDTO ctdo)
        {
            var how = unitOfWork.User.GetById(ctdo.AttendeeId);
            if (how == null) { return false; }
            var res = unitOfWork.Registration.GetById(ctdo.RegistId);
            if (res == null) { return false; }
            var result = unitOfWork.Registration.userHaveRegist(ctdo.AttendeeId, ctdo.RegistId);
            if (result)
            {
                unitOfWork.Registration.Delete(res);
                unitOfWork.SaveAll();
                return true;


            }
            return false;
        }

        public List<GetRegistationDTO> GetRegistations(Guid Aid)
        {
            var how = unitOfWork.User.GetById(Aid);
            if (how == null) { return null; }
            var list = unitOfWork.Registration.Registrationslist(Aid);
            var newlist = new List<GetRegistationDTO>();
            foreach (var item in list)
            {
                var Item = new GetRegistationDTO();
                Item.UserId = item.UserId;
                Item.SessionId = item.SessionId;
                Item.R_Id = item.R_Id;
                Item.RegistedAt = item.RegistedAt;
                newlist.Add(Item);
            }
            return newlist;
        }

        public List<GetAttendeesDTO> GetAttendees(Guid Sid)
        {
            var search=unitOfWork.Session.GetById(Sid);
            if (search == null)
                return null;
            var list = unitOfWork.Registration.Listattendees(Sid);
            var newlist= new List<GetAttendeesDTO>();
            foreach(var item in list)
            {
                var Item =new GetAttendeesDTO();
                Item.UserId = item.UserId;
                Item.Name = item.User.FullName;
                newlist.Add(Item) ;
            }
            return newlist;
        }
    }
}
