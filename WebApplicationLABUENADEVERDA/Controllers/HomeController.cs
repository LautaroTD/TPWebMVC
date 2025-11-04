using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplicationLABUENADEVERDA.Models;

namespace WebApplicationLABUENADEVERDA.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Denegado()
        {
            return View(); //OK, entiendo, cada pagina a la que quieres mandar a alguien debe tener un metodo que haga eso en el controlador, osea, "/Home/index" no te manda a la pagina Index en la carpeta Home, Te manda al metodo Index en el controlador Home, y despues el return te manda a la pagina. AJAM

        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
