using FinalProject.DTO;

namespace FinalProject.Interfaces
{
    public interface IRegisteService
    {
        bool regist(Guid sessionId , PostRegisDTOt prg);
        bool Cancelled(CancelledRegistDTO cdto);
        
        List<GetRegistationDTO> GetRegistations(Guid Aid);
        List<GetAttendeesDTO> GetAttendees(Guid Sid);
    }
}
