using System.ComponentModel.DataAnnotations;

namespace WebAeroMexicoPrueba.Models
{
    public class ReservacionRequest
    {
        [Required]
        public List<Vuelo> Vuelos { get; set; }

        [Required]
        public List<Pasajero> Pasajeros { get; set; }
    }
}
