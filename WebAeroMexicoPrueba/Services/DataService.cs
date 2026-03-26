using WebAeroMexicoPrueba.Models;

namespace WebAeroMexicoPrueba.Services
{
    public class DataService
    {
        public List<Pasajero> Pasajeros { get; set; } = new List<Pasajero>();
        public List<Vuelo> Vuelos { get; set; } = new List<Vuelo>()
        {
            new Vuelo{ NumeroVuelo = "AM123", Origen = "MX", Destino = "US", FechaSalida = DateTime.Now.AddDays(1) },

            new Vuelo{ NumeroVuelo = "AM456", Origen = "MX", Destino = "CA", FechaSalida = DateTime.Now.AddDays(2) }
        };

        
    }
}
