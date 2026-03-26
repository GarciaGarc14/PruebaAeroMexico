using System.ComponentModel.DataAnnotations;

namespace WebAeroMexicoPrueba.Models
{
    public class LoginRequest
    {
        public string User { get; set; }
        public string Password { get; set; }
    }
}
