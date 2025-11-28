using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; // Necesario para [Required]
using System.Linq;
using System.Web;

namespace Monster_University_DOTNET.Models
{
    // Este modelo solo sirve para validar el FORMULARIO de entrada
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El usuario o correo es obligatorio")]
        [Display(Name = "Usuario")]
        public string UsuarioIngresado { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string PasswordIngresado { get; set; }
    }
}