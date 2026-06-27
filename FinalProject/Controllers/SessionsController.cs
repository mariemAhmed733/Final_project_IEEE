using FinalProject.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using FinalProject.DTO;
using Microsoft.AspNetCore.Http.HttpResults;
namespace FinalProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SessionsController : ControllerBase
    {
        private readonly ISessionServices sessionService;
        public SessionsController(ISessionServices sessionService)
        {
            this.sessionService = sessionService;
        }

        [HttpGet]
        [Route("/api/events/{eventId}/sessions")]
        public ActionResult GetSessionsByEventId(Guid id)
        {
            var result=sessionService.GetSessions(id);
            if(result == null) {return NotFound();}
            return Ok(result);
        }

        [HttpGet]
        [Route("/api/sessions/{id}")]
        public ActionResult GetSession(Guid id)
        {
            var result=sessionService.GetSession(id);
            if(result == null) {return NotFound();}
            return Ok(result);
        }

        [HttpPost]
        [Route("/api/events/{eventId}/sessions")]
        [Authorize(Roles = "Admin")]
        public IActionResult CreatSession(Guid id,CreateSessionDTO csdto)
        {
            var result = sessionService.AddSessions(id, csdto);
            if(result == null) {return NotFound("This event does not exist");}
            return Created("Created in database",result);

        }
        [HttpPut]
        [Route("/api/sessions/{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateSession(Guid id, GetSessionsDTO gsdto)
        {
            var result = sessionService.UpdateSession(id, gsdto);
            if (result == null) { return NotFound(); }
            return Ok(result);
        }
        [HttpDelete]
        [Route("/api/sessions/{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteSession(Guid id)
        { 
          var result=sessionService.DeleteSessions(id);
            if(!result)
                return NotFound();
            return Ok();
        }
        [HttpGet]
        [Route("/api/speakers/sessions")]
        public IActionResult GetSpeakerSession(Guid id) 
        {
            var result=sessionService.GetSpeakerSessions(id);
            if( result == null) return NotFound();
            return Ok(result);
        }
    }
}
