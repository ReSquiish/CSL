using CSL_API.Data.NewFolder;
using CSL_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CSL_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : Controller
    {
        private readonly AuthService _authService;

        public UserController(AuthService authService)
        {
            _authService = authService;
        }


        [HttpGet]
        [Authorize]
        public IActionResult Get()
        {
            return Ok();
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var token = _authService.Login(request.Username,request.Password);
            if (token == null)
                return BadRequest("No user as that name");

            return Ok(token);
        }
    }
}
