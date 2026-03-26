using Microsoft.AspNetCore.Mvc;
using WebAeroMexicoPrueba.Models;

namespace WebAeroMexicoPrueba.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservacionController : ControllerBase
    {
        [HttpPost]
        public IActionResult CreateReservation([FromBody] ReservacionRequest request)
        {
            try
            {
                if (request == null || request.Vuelos == null || request.Pasajeros == null)
                    return BadRequest("vuelos y pasajeros no pueden ser nulos");

                if (!request.Vuelos.Any() || !request.Pasajeros.Any())
                    return BadRequest("las listas no pueden estar vacías");

                return Ok("Reservación creada");
            }
            catch
            {
                return StatusCode(500, "Error interno");
            }
        }
    }
}
