using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Monster_University_DOTNET.Models;

namespace Monster_University_DOTNET.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home/Index
        public ActionResult Index()
        {
            // 1. Verificar seguridad (Si no hay sesión, al login)
            if (Session["UsuarioLogueado"] == null)
            {
                return RedirectToAction("Login", "Access");
            }

            // 2. Recuperar el usuario de la memoria
            Usuario usuarioActual = Session["UsuarioLogueado"] as Usuario;

            // 3. Enviarlo a la vista para ver sus datos
            return View(usuarioActual);
        }
    }
}