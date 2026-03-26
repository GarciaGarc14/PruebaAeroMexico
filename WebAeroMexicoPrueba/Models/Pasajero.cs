using System.ComponentModel.DataAnnotations;

namespace WebAeroMexicoPrueba.Models
{
    public class Pasajero
    {
        [Required]
        public string Nombre { get; set; }

        [Required]
        public string Apellido { get; set; }
    }
}
