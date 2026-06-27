using FinalProject.Model;
namespace FinalProject.Interfaces
{
    public interface IUserRepo : InterfacesRepo<User>
    {
        User GetByEmail(string email);
    }
}
