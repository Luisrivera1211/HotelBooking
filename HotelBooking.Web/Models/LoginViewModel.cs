using System.ComponentModel.DataAnnotations;
using HotelBooking.Application.DTOs.Employee;

namespace HotelBooking.Web.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
        public string? ReturnUrl { get; set; }

        public LoginDto ToDto() => new()
        {
            Email = Email,
            Password = Password,
        };
    }
}
