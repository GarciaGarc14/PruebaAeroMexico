using Microsoft.AspNetCore.Mvc;
using WebAeroMexicoPrueba.Models;

namespace WebAeroMexicoPrueba.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        [HttpPost]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.User) || string.IsNullOrEmpty(request.Password))
                return BadRequest("Usuario y contraseña requeridos");

            if (request.User == "admin" && request.Password == "1234")
            {
                return Ok("Autorice");
            }
            return Unauthorized("No Autorice");
        }
    }
}
