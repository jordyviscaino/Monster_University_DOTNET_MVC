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

        public ActionResult Register()
        {
            if (Session["UsuarioLogueado"] != null) return RedirectToAction("Index", "Home");
            // Cargamos las listas para los Dropdowns
            LogicaAcceso logica = new LogicaAcceso();

            // ViewBag se usa para pasar datos auxiliares a la vista
            ViewBag.ListaSexos = new SelectList((System.Collections.IEnumerable)logica.ObtenerSexos(), "Id", "Nombre");
            ViewBag.ListaEstadoCivil = new SelectList((System.Collections.IEnumerable)logica.ObtenerEstadosCiviles(), "Id", "Nombre");

            return View();
        }

        // POST: Access/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegistroViewModel modelo)
        {
            LogicaAcceso logica = new LogicaAcceso();

            // 1. Validar modelo (Data Annotations)
            if (ModelState.IsValid)
            {
                string error = "";
                bool resultado = logica.RegistrarUsuario(modelo, out error);

                if (resultado)
                {
                    // Éxito: Redirigir al Login con mensaje
                    TempData["Mensaje"] = "¡Cuenta creada exitosamente! Por favor inicia sesión.";
                    return RedirectToAction("Login");
                }
                else
                {
                    // Error de lógica (ej: correo duplicado)
                    ViewBag.Error = error;
                }
            }

            // Si falló algo, recargamos las listas para que no se rompa la vista
            ViewBag.ListaSexos = new SelectList((System.Collections.IEnumerable)logica.ObtenerSexos(), "Id", "Nombre");
            ViewBag.ListaEstadoCivil = new SelectList((System.Collections.IEnumerable)logica.ObtenerEstadosCiviles(), "Id", "Nombre");

            return View(modelo);
        }
    }
}