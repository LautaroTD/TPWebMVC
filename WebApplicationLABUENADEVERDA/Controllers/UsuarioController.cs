using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebApplicationLABUENADEVERDA.Models;

namespace WebApplicationLABUENADEVERDA.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly ctDBContext _context;

        public UsuarioController(ctDBContext context)
        {
            _context = context;
        }
        // GET: UsuarioController
        [Authorize(Policy = "AdminPolicy")]
        public ActionResult Index()
        {
            var usuarios = _context.UsuarioTable.ToList(); //aca pasas de la base de datos que estaba copiada en el controlador (_context, copiada en el constructor del context), a la variable usuarios, que luego es mandado al a vista index dentro de la carpeta usuario.
            return View(usuarios);
        }
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Create() => View();

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Create(string nombre, string contrasena, string rol)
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
                Id = IdNueva,
                Nombre = nombre,
                Rol = rol
            };

            newUser.Contrasena = passwordHasher.HashPassword(newUser, contrasena);

            _context.UsuarioTable.Add(newUser);
            await _context.SaveChangesAsync();

            // Opcional: loguear automáticamente tras registro

            return RedirectToAction("Index", "Usuario");
        }

        public async Task<IActionResult> Edit(string id)
        {
            //tip: si quere pasar una variable del edit get (este) al edit post (el otro), tenes que agregarla en el formulario, las variables de aca se pasan al formulario, las que no se declaran en el formulario se pierden.
            //la linea 'var cable = await _context.CableTable.FindAsync(id);' no te estuvo funcionando porque id es ENTERO y IdCab es STRING. creo. y como las rutas son en int olvidate, cagate. pto. tene que transformarlas si o si.

            var cable = await _context.UsuarioTable.FindAsync(id);
            if (cable == null)
            {
                return NotFound();
            }
            return View(cable);
        }

        // POST: CableController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, UsuarioTable cable)
        { //Nota CLAVE: la parte de "int id" viene de la RUTA del /CableController/Edit/numero, NO del formulario. de eso viene el objeto. Y por eso te esta cagando, porque el Id de tus tablas son string, y vos usas int porque los generas aleatoriamente. Que gana no?
            
            if (id != cable.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cable);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.UsuarioTable.Any(e => e.Id == cable.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            return View(cable);
        }

        // GET: UsuarioController/Details/5
        public async Task<IActionResult> Delete(int? id)
        {
            string idTrans = id.ToString();

            if (id == null)
            {
                return NotFound();
            }

            var producto = await _context.UsuarioTable
                .FirstOrDefaultAsync(m => m.Id == idTrans);

            if (producto == null)
            {
                return NotFound();
            }

            return View(producto);
        }

        // POST: CableController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, IFormCollection collection)
        {
            string idTrans = id.ToString();
            var producto = await _context.UsuarioTable.FindAsync(idTrans);
            _context.UsuarioTable.Remove(producto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // POST: UsuarioController/Delete/5
        
    }
}
