using System.Web.Mvc;
using Monster_University_DOTNET.Models; // Importante para ver 'LogicaAcceso' y 'Usuario'

namespace Monster_University_DOTNET.Controllers
{
    public class AccessController : Controller
    {
        // GET: Access/Login (Muestra la pantalla)
        public ActionResult Login()
        {
            // Si ya estoy logueado, no me muestres el login, mándame al Home
            if (Session["UsuarioLogueado"] != null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // POST: Access/Login (Recibe los datos del formulario)
        [HttpPost]
        public ActionResult Login(string userLogin, string passLogin)
        {
            // 1. Validar que no envíen campos vacíos
            if (string.IsNullOrEmpty(userLogin) || string.IsNullOrEmpty(passLogin))
            {
                ViewBag.Error = "Debe ingresar usuario y contraseña.";
                return View();
            }

            // 2. Llamar a nuestra Lógica
            LogicaAcceso logica = new LogicaAcceso();
            Usuario usuarioEncontrado = logica.ValidarUsuario(userLogin, passLogin);

            // 3. Verificar respuesta
            if (usuarioEncontrado != null)
            {
                // ¡LOGIN EXITOSO!
                // Guardamos todo el objeto usuario en la sesión para usarlo en otras páginas
                Session["UsuarioLogueado"] = usuarioEncontrado;

                // Redirigimos al Dashboard principal
                return RedirectToAction("Index", "Home");
            }
            else
            {
                // LOGIN FALLIDO
                ViewBag.Error = "Credenciales incorrectas o usuario inactivo.";
                return View();
            }
        }

        // GET: Access/Logout (Para el botón de salir)
        public ActionResult Logout()
        {
            Session["UsuarioLogueado"] = null;
            Session.Abandon();
            return RedirectToAction("Login");
        }
    }
}