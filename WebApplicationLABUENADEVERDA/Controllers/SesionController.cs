using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Drawing.Text;
using System.Security.Claims;
using WebApplicationLABUENADEVERDA.Models;

namespace WebApplicationLABUENADEVERDA.Controllers
{
    public class SesionController : Controller
    {
        private readonly ctDBContext _context;

        //NOTA: Implementa servicios, tendras que pasarle a chatgpt el modelo de datos "UsuarioTable", creo que la vista "Register" y "Login", este controlador o el de usuario, y decirle que no tenes configurado ningun servicio en el program.cs. de ser posible tambien la estructura de la carpetas.

        public SesionController(ctDBContext context)
        {
            _context = context;
        }

        //ESTA COSA DE #region ESTA GOD
        #region Login

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login(string nombre, string contrasena, string rol)
        {
            var user = _context.UsuarioTable.FirstOrDefault(u => u.Nombre == nombre && u.Rol == rol);

            if (user != null)
            {
                await HttpContext.SignOutAsync("MyCookieAuth");

                // Opcional: limpiar más cookies
                Response.Cookies.Delete("MyCookieAuth");

                var passwordHasher = new PasswordHasher<UsuarioTable>();
                var verificationResult = passwordHasher.VerifyHashedPassword(user, user.Contrasena, contrasena);

                if (verificationResult == PasswordVerificationResult.Success)
                {
                    var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Nombre),
                new Claim(ClaimTypes.Role, user.Rol)
            };

                    var identity = new ClaimsIdentity(claims, "MyCookieAuth");
                    var principal = new ClaimsPrincipal(identity);

                    await HttpContext.SignInAsync("MyCookieAuth", principal);

                    return RedirectToAction("Index", "Home");
                }
            }

            ViewBag.Error = "Usuario o contraseña inválidos";
            return View();
        }

        #endregion

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("MyCookieAuth");

            // Opcional: limpiar más cookies
            Response.Cookies.Delete("MyCookieAuth");

            return RedirectToAction("Index", "Home");
        }

        #region Register

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Register() => View();

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Register(string nombre, string contrasena, string rol)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Datos inválidos";
                return View();
            }

            var existingUser = _context.UsuarioTable.FirstOrDefault(u => u.Nombre == nombre && u.Rol == rol);
            if (existingUser != null)
            {
                ViewBag.Error = "El usuario ya existe";
                return View();
            }

            Random rnd = new Random();

            int rndNuevo;

            string IdNueva;

            do
            {
                
                rndNuevo = rnd.Next(-999999999, 999999999);

                IdNueva = rndNuevo.ToString();
            
                existingUser = _context.UsuarioTable.FirstOrDefault(u => u.Id == IdNueva);
            }
            while (existingUser != null);


            var passwordHasher = new PasswordHasher<UsuarioTable>();
            var newUser = new UsuarioTable
            {
                Id =  IdNueva,
                Nombre = nombre,
                Rol = rol
            };

            await HttpContext.SignOutAsync("MyCookieAuth");

            // Opcional: limpiar más cookies
            Response.Cookies.Delete("MyCookieAuth");

            var claims = new List<Claim>
            {
            new Claim(ClaimTypes.Name, newUser.Nombre),
            new Claim(ClaimTypes.Role, newUser.Rol) //Esto es muy importante, pues puedes usar este "Role" junto el "[Authorize]", algo asi "[Authorize(Roles = "Administrador")]"
            };


            newUser.Contrasena = passwordHasher.HashPassword(newUser, contrasena);

                _context.UsuarioTable.Add(newUser);
                await _context.SaveChangesAsync();

            // Opcional: loguear automáticamente tras registro

            var identity = new ClaimsIdentity(claims, "MyCookieAuth");
            var principal = new ClaimsPrincipal(identity);
            
            await HttpContext.SignInAsync("MyCookieAuth", principal);
            return RedirectToAction("Index", "Home");
        }

        #endregion
    }
}
