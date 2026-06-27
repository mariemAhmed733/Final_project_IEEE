using FinalProject.DTO;
using FinalProject.Enums;
using FinalProject.Interfaces;
using FinalProject.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventsControllercs: ControllerBase
    {
        private readonly IEventServices eventsService;
        public EventsControllercs(IEventServices eventsService)
        {
            this.eventsService = eventsService;
        }
        [HttpGet]
        [Route("GetEvents")]
        public IActionResult GetEvents(int page ,int size) 
        { 
            var result=eventsService.GetEvents(page, size);
            return Ok(result);
        }


        [HttpGet]
        [Route("GetEventById")]
        public IActionResult GetEventById(Guid id)
        {
            var result= eventsService.GetEventSession(id);
            if(result == null) { return NotFound("Event not Found"); }
            return Ok(result);
        }
        [HttpPost]
        [Route("CreatEvent")]
        [Authorize(Roles = "Admin")]
        public IActionResult CreatEvent(CreateEventDTO cdto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var newEvent= eventsService.AddEvent(cdto);
            return Created("Successfully created", cdto);

        }
        [HttpPut]
        [Route("updateEvent")]
        [Authorize(Roles ="Admin")]
        public IActionResult update(Guid id,CreateEventDTO cdto)
        { var result= eventsService.UpdatedEvent(id, cdto);
            if (result == null) { return NotFound(); }
            return Ok(result);

        }
        [HttpDelete]
        [Route("DeletEvent")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteEvent(Guid id)
        {
            var result = eventsService.DeleteEvent(id);
            if (!result) return NotFound();
            return Ok(result);
        }





    }
   

}
