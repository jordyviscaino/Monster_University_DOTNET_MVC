using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Collections.Generic; 
using System.Data.Entity.Infrastructure;
using System.Data.Entity; 
using System.Transactions; // <-- añadido para TransactionScope
namespace Monster_University_DOTNET.Models
{
    public class LogicaAcceso
    {
        // -------------------------------------------------------------------------
        // METODO 1: VALIDAR USUARIO (LOGIN)
        // -------------------------------------------------------------------------
        public Usuario ValidarUsuario(string login, string passwordPlano)
        {
            Usuario usuarioRetorno = null;

            using (var db = new SistemaMonsterEntities())
            {
                try
                {
                    // 1. Convertir la contraseña a Hash
                    string passHash = GenerarSHA256(passwordPlano);

                    // 2. Llamada al Procedimiento Almacenado
                    var resultado = db.sp_ValidarAcceso(login).FirstOrDefault();

                    // 3. Validar si trajo datos
                    if (resultado != null)
                    {
                        // 4. Comparar contraseñas
                        if (resultado.XEUSU_PASWD == passHash)
                        {
                            // 5. Mapear los datos al modelo 'Usuario'
                            usuarioRetorno = new Usuario
                            {
                                Login = resultado.XEUSU_LOGIN,
                                Estado = resultado.XEEST_CODIGO,
                                Nombre = resultado.PEPER_NOMBRE,
                                Apellido = resultado.PEPER_APELLIDO,
                                Email = resultado.PEPER_EMAIL,
                                // ROL INVITADO: Si es nulo, asignamos "INV"
                                RolCodigo = resultado.PEROL_CODIGO ?? "INV",
                                DepartamentoCodigo = resultado.PEDEP_CODIGO,
                                CodigoEstudiante = resultado.AEEST_CODIGO
                            };
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error en ValidarUsuario: " + ex.Message);
                }
            }

            return usuarioRetorno;
        }

        // -------------------------------------------------------------------------
        // METODO 2: REGISTRAR USUARIO (CREATE)
        // -------------------------------------------------------------------------
        public bool RegistrarUsuario(RegistroViewModel modelo, out string mensajeError)
        {
            mensajeError = "";
            using (var db = new SistemaMonsterEntities())
            {
                // Usamos TransactionScope para compatibilidad si BeginTransaction() no está disponible
                using (var scope = new TransactionScope())
                {
                    try
                    {
                        // 1. Validaciones Previas (Duplicados)
                        if (db.PEPER_PERS.Any(p => p.PEPER_CEDULA == modelo.Cedula))
                        {
                            mensajeError = "Ya existe una persona con esa cédula.";
                            return false;
                        }
                        if (db.PEPER_PERS.Any(p => p.PEPER_EMAIL == modelo.Email))
                        {
                            mensajeError = "El correo ya está registrado.";
                            return false;
                        }
                        if (db.XEUSU_USUAR.Any(u => u.XEUSU_LOGIN == modelo.Email))
                        {
                            mensajeError = "El usuario ya existe.";
                            return false;
                        }

                        // 2. Insertar Persona
                        var nuevaPersona = new PEPER_PERS
                        {
                            PEPER_CODIGO = modelo.Cedula,
                            PEPER_CEDULA = modelo.Cedula,
                            PEPER_NOMBRE = modelo.Nombre.ToUpper(),
                            PEPER_APELLIDO = modelo.Apellido.ToUpper(),
                            PEPER_EMAIL = modelo.Email,
                            PSEX_CODIGO = modelo.SexoCodigo,
                            PEESC_CODIGO = modelo.EstadoCivilCodigo,
                            // Defaults obligatorios
                            PEPER_FECHANACI = DateTime.Now.AddYears(-18),
                            PEPER_CARGAS = 0,
                            PEPER_DIRECCION = "Sin Dirección",
                            PEPER_CELULAR = "0000000000",
                            PEPER_TELDOM = "0000000"
                        };

                        db.PEPER_PERS.Add(nuevaPersona);
                        db.SaveChanges(); // Guardar para generar FK

                        // 3. Insertar Usuario
                        var nuevoUsuario = new XEUSU_USUAR
                        {
                            XEUSU_LOGIN = modelo.Email, // Login = Email
                            PEPER_CODIGO = nuevaPersona.PEPER_CODIGO,
                            XEUSU_PASWD = GenerarSHA256(modelo.Password), // Encriptar
                            XEEST_CODIGO = "A", // Activo
                            XEUSU_FECCRE = DateTime.Now,
                            XEUSU_FECMOD = DateTime.Now,
                            XEUSU_PIEFIR = "WEB_REG"
                        };

                        db.XEUSU_USUAR.Add(nuevoUsuario);
                        db.SaveChanges();

                        // 4. Confirmar todo (TransactionScope)
                        scope.Complete();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        // No es necesario hacer rollback explícito: si no se llama a scope.Complete() se revierte.
                        mensajeError = "Error técnico: " + ex.Message;
                        if (ex.InnerException != null)
                            mensajeError += " | " + ex.InnerException.Message;
                        return false;
                    }
                }
            }
        }

        // -------------------------------------------------------------------------
        // METODOS AUXILIARES (COMBOS Y HASH)
        // -------------------------------------------------------------------------
        public object ObtenerSexos()
        {
            using (var db = new SistemaMonsterEntities())
            {
                return db.PSEX_SEXO.Select(x => new { Id = x.PSEX_CODIGO, Nombre = x.PSEX_DESCRI }).ToList();
            }
        }

        public object ObtenerEstadosCiviles()
        {
            using (var db = new SistemaMonsterEntities())
            {
                return db.PEESC_ESTCIV.Select(x => new { Id = x.PEESC_CODIGO, Nombre = x.PEESC_DESCRI }).ToList();
            }
        }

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