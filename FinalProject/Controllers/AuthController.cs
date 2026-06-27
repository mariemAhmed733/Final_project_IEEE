using FinalProject.DTO;
using FinalProject.Enums;
using FinalProject.Interfaces;
using FinalProject.Services;
using Microsoft.AspNetCore.Mvc;
namespace FinalProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService authService;
        public AuthController(IAuthService authService)
        {
            this.authService = authService;
        }
        [HttpPost]
        [Route("Register")]
        public IActionResult Register(RegisterDTO registerDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (!Enum.IsDefined(typeof(UserRoles), registerDTO.Roles)) { return BadRequest("Invalid Role"); }
            var result = authService.register(registerDTO);
            if (!result)
            {
                return BadRequest("This email already exists");
            }
            var profile = new ProfileDTO
            {
                FullName = registerDTO.FullName,
                Email = registerDTO.Email,
                Roles = registerDTO.Roles.ToString()
            };
            return Created("New user Registed ",profile);
        }

        [HttpPost]
        [Route("Login")]
        public IActionResult Login(loginDTO ldto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result=authService.Login(ldto);
            if (result==null)
            {
                return Unauthorized("Invalid Email or Password");
            }
            return Ok(result);
        }

    }
}
