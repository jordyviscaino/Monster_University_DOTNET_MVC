using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Monster_University_DOTNET.Models
{
    public class LogicaAcceso
    {
        // Método principal para validar el ingreso
        public Usuario ValidarUsuario(string login, string passwordPlano)
        {
            Usuario usuarioRetorno = null;

            // AQUI USAMOS EL NOMBRE EXACTO QUE ENCONTRASTE
            using (var db = new Monster_UniversityEntities1())
            {
                try
                {
                    // 1. Convertir la contraseña que escribe el usuario a Hash SHA256
                    // (Porque en la BD guardamos el hash, no el texto plano)
                    string passHash = GenerarSHA256(passwordPlano);

                    // 2. Llamar al Procedimiento Almacenado
                    // Entity Framework expone el SP como un método del contexto
                    var resultado = db.sp_ValidarAcceso(login).FirstOrDefault();

                    // 3. Validar si trajo datos
                    if (resultado != null)
                    {
                        // 4. Comparar contraseñas (Hash vs Hash)
                        if (resultado.XEUSU_PASWD == passHash)
                        {
                            // 5. Si coinciden, llenamos el modelo 'Usuario' para la sesión
                            usuarioRetorno = new Usuario
                            {
                                Login = resultado.XEUSU_LOGIN,
                                Estado = resultado.XEEST_CODIGO,
                                Nombre = resultado.PEPER_NOMBRE,
                                Apellido = resultado.PEPER_APELLIDO,
                                Email = resultado.PEPER_EMAIL,
                                RolCodigo = resultado.PEROL_CODIGO,
                                DepartamentoCodigo = resultado.PEDEP_CODIGO,
                                CodigoEstudiante = resultado.AEEST_CODIGO
                            };
                        }
                    }
                }
                catch (Exception ex)
                {
                    // En un entorno real, aquí guardarías el log del error
                    throw new Exception("Error en LogicaAcceso: " + ex.Message);
                }
            }

            return usuarioRetorno;
        }

        // Método auxiliar para generar SHA256 (Estático para usarlo donde sea)
        public static string GenerarSHA256(string str)
        {
            if (string.IsNullOrEmpty(str)) return "";

            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(str);
                var hash = sha256.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }
    }
}