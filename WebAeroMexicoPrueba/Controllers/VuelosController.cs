using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using WebAeroMexicoPrueba.Services;

namespace WebAeroMexicoPrueba.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class VuelosController : ControllerBase
    {
        private readonly DataService _data;
        public VuelosController(DataService data)
        {
            _data = data;
        }

        [HttpGet]
        public IActionResult GetVuelos(DateTime FechaInicio, DateTime FechaFin)
        {
            var result = _data.Vuelos.Where(f =>
            {
                DateTime fechaVuelo = f.FechaSalida;

                return fechaVuelo >= FechaInicio && fechaVuelo <= FechaFin;
            });

            return Ok(result);
        }
    }
}