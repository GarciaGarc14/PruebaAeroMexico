using Microsoft.AspNetCore.Mvc;
using WebAeroMexicoPrueba.Models;
using WebAeroMexicoPrueba.Services;

namespace WebAeroMexicoPrueba.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PasajerosController : ControllerBase
    {
        private readonly DataService _data;

        public PasajerosController(DataService data)
        {
            _data = data;
        }

        [HttpPost]
        public IActionResult AddPassenger([FromBody] Pasajero passenger)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _data.Pasajeros.Add(passenger);

            return Ok(passenger);
        }
        [HttpGet]
        public IActionResult GetPasajeros()
        {
            return Ok(_data.Pasajeros);
        }
    }
}
