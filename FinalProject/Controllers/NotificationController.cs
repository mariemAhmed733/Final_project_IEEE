using FinalProject.DTO;
using FinalProject.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService notificationService;
        public NotificationController(INotificationService notificationService)
        {
            this.notificationService = notificationService;
        }
        [HttpGet]
        [Route("/api/notifications")]
        [Authorize]
        public IActionResult Get()
        {
            var userEmail = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
            if ((string)userEmail == null) { return Unauthorized(); }
            var res=notificationService.GetNotifications(userEmail);
            if(res == null) { return NotFound(); }
            return Ok(res);

        }

        [HttpPut]
        [Route("/api/notifications/{id}/read")]
        [Authorize]
        public IActionResult notification(ReadNotificationDTO rdto)
        {
            var userEmail = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
            if ((string)userEmail == null) { return Unauthorized(); }
            var res=notificationService.read(rdto);
            if(!res)
                { return NotFound(); }
            return Ok();
        }
        [HttpPut]
        [Route("/api/notifications/read-all")]
        [Authorize]
        public IActionResult readAll()
        {
            var userEmail = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
            if ((string)userEmail == null) { return Unauthorized(); }
            var res= notificationService.readAll(userEmail);
            if( res == null) { return NotFound(); }
            return Ok();
        }
    }
}
