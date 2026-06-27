using FinalProject.Model;

namespace FinalProject.Interfaces
{
    public interface IRegistrationRepo : InterfacesRepo<Registrations>
    {
        bool userHaveRegist(Guid Uid, Guid Rid);
        List<Registrations> Registrationslist(Guid Aid);
        List<Registrations> Listattendees(Guid Sid);
    }
}
