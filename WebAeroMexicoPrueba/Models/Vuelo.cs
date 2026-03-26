using System.ComponentModel.DataAnnotations;

namespace WebAeroMexicoPrueba.Models
{
    public class Vuelo
    {
        [Required]
        [StringLength(4)]
        public string NumeroVuelo { get; set; }

        [Required]
        [StringLength(2)]
        public string Origen { get; set; }

        [Required]
        [StringLength(2)]
        public string Destino { get; set; }

        [Required]
        public DateTime FechaSalida { get; set; }
    }
}
