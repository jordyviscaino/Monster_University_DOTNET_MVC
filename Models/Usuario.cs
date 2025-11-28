using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
// Agregamos DataAnnotations por si necesitamos validar en el futuro
using System.ComponentModel.DataAnnotations;

namespace Monster_University_DOTNET.Models
{
    public class Usuario
    {
        // 1. Credenciales y Sistema
        public string Login { get; set; }      // Mapea a: XEUSU_LOGIN
        public string PasswordHash { get; set; } // Mapea a: XEUSU_PASWD (El Hash de la BD)
        public string Estado { get; set; }     // Mapea a: XEEST_CODIGO ('A' o 'I')

        // 2. Información Personal (Para mostrar "Bienvenido, Juan")
        public string Nombre { get; set; }     // Mapea a: PEPER_NOMBRE
        public string Apellido { get; set; }   // Mapea a: PEPER_APELLIDO
        public string Email { get; set; }      // Mapea a: PEPER_EMAIL

        // 3. Roles y Permisos (Para redirigir a la pantalla correcta)
        public string RolCodigo { get; set; }       // Mapea a: PEROL_CODIGO (Ej: 'ADM', 'DOC')
        public string DepartamentoCodigo { get; set; } // Mapea a: PEDEP_CODIGO

        // 4. Específico de Estudiante (Será null si es un empleado)
        public string CodigoEstudiante { get; set; } // Mapea a: AEEST_CODIGO

        // Propiedad de ayuda (Solo lectura) para obtener nombre completo
        public string NombreCompleto
        {
            get { return $"{Nombre} {Apellido}"; }
        }
    }
}