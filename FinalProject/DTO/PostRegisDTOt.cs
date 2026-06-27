using System.ComponentModel.DataAnnotations;

namespace FinalProject.DTO
{
    public class PostRegisDTOt
    {
        [Required(ErrorMessage ="Enter your id")]
       public Guid A_Id { get; set; }
       public bool IsCancelled { get; set; } = false;
    }
}
