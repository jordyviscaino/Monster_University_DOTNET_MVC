using System;
using System.ComponentModel.DataAnnotations;

namespace Monster_University_DOTNET.Models
{
    public class RegistroViewModel
    {
        // Datos Personales
        [Required(ErrorMessage = "La cédula es obligatoria")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "La cédula debe tener 10 dígitos")]
        public string Cedula { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El apellido es obligatorio")]
        public string Apellido { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Ingrese un correo válido")]
        public string Email { get; set; }

        // Datos de Catálogos (Dropdowns)
        [Required]
        [Display(Name = "Género")]
        public string SexoCodigo { get; set; } // 'M', 'F'

        [Required]
        [Display(Name = "Estado Civil")]
        public string EstadoCivilCodigo { get; set; } // 'S', 'C', etc.

        // Seguridad
        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [StringLength(100, ErrorMessage = "La contraseña debe tener al menos {2} caracteres.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirmar contraseña")]
        [Compare("Password", ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmPassword { get; set; }
    }
}