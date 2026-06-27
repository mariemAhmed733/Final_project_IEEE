using FinalProject.DTO;

namespace FinalProject.Interfaces
{
    public interface IAuthService
    {
        bool register(RegisterDTO rdto);
        LoginResultDTO Login(loginDTO ldto);
       
            
    }
}
