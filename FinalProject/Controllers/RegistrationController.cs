using Microsoft.AspNetCore.Mvc;
using FinalProject.Interfaces;
using FinalProject.DTO;
using Microsoft.AspNetCore.Authorization;

namespace FinalProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegistrationController : ControllerBase
    {
        private readonly IRegisteService registeService;
        public RegistrationController(IRegisteService registeService)
        {
            this.registeService = registeService;
        }
        [HttpPost]
        [Route("/api/sessions/{id}/register")]
        public IActionResult Registation(Guid id , PostRegisDTOt prd)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = registeService.regist(id, prd);
            if (!result)
                return NotFound();
            return Ok();
        }
        [HttpDelete]
        [Route("/api/registrations/{id}")]
        public IActionResult Delete(CancelledRegistDTO cdto)
        {
            var result =registeService.Cancelled(cdto);
            if (!result) return NotFound();
            return Ok();
        }
        [HttpGet]
        [Route("/api/registrations/my")]
        public IActionResult Get(Guid id)
        {
            var res=registeService.GetRegistations(id);
            if(res == null)
                return NotFound();
            return Ok(res);
        }

        [HttpGet]
        [Route("/api/sessions/{id}/attendees")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAttendees(Guid id)
        {
            var result=registeService.GetAttendees(id);
            if(result == null)
                return NotFound();
            return Ok(result);
        }
    }
}
