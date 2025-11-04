using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using WebApplicationLABUENADEVERDA.Models;

namespace WebApplicationLABUENADEVERDA.Controllers
{
    public class PerifericoController : Controller
    {
        // GET: PerifericoController
        private readonly ctDBContext _context;

        public PerifericoController(ctDBContext context)
        {
            _context = context;
        }

        // GET: CableController
        public async Task<IActionResult> Index()
        {
            return View(await _context.PerifericoTable.ToListAsync());
        }

        // GET: CableController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        [Authorize(Policy = "CreatePublicacionesSuperiorPolicy")]
        public IActionResult Createsuperior()
        {
            return View(new CableTable());
        }

        // POST: CableController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Createsuperior([Bind("IdCab,NombreCab,PrecioCab,Url,Descripcion,Publicador")] PerifericoTable cable)
        {
            if (_context.PerifericoTable.Any(c => c.IdPer == cable.IdPer))
            {
                ModelState.AddModelError("IdPer", "El Id ya existe en la base de datos.");
            }

            if (_context.CableTable.Any(c => c.Publicador == cable.Publicador))
            {
                ModelState.AddModelError("IdPer", "El Id ya existe en la base de datos.");
            }
            else if (cable.Publicador.IsNullOrEmpty())
            {
                ModelState.AddModelError("Publicador", "Publicador no puede estar vacio.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(cable);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            else
            {
                var errores = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            }

            return View(cable);
        }

        // GET: CableController/Create
        [Authorize(Policy = "CreatePublicacionesDefaultPolicy")]
        public IActionResult Create()
        {
            return View(new PerifericoTable());
        }

        // POST: CableController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdPer,NombrePer,PrecioPer,TipoPer,Url,Descripcion,Publicador")] PerifericoTable cable)
        {
            if (_context.PerifericoTable.Any(c => c.IdPer == cable.IdPer))
            {
                ModelState.AddModelError("IdPer", "El Id ya existe en la base de datos.");
            }

            cable.Publicador = User.Identity.Name;

            if (ModelState.IsValid)
            {
                _context.Add(cable);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            else
            {
                var errores = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            }

            return View(cable);
        }

        // GET: CableController/Edit/5
        [Authorize(Policy = "EditarPublicacionesPolicy")]
        public async Task<IActionResult> Edit(string id)
        {
            //tip: si quere pasar una variable del edit get (este) al edit post (el otro), tenes que agregarla en el formulario, las variables de aca se pasan al formulario, las que no se declaran en el formulario se pierden.
            //la linea 'var cable = await _context.PerifericoTable.FindAsync(id);' no te estuvo funcionando porque id es ENTERO y IdPer es STRING. creo. y como las rutas son en int olvidate, cagate. pto. tene que transformarlas si o si.

            var cable = await _context.PerifericoTable.FindAsync(id);
            if (cable == null)
            {
                return NotFound();
            }
            return View(cable);
        }

        // POST: CableController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, PerifericoTable cable)
        { //Nota CLAVE: la parte de "int id" viene de la RUTA del /CableController/Edit/numero, NO del formulario. de eso viene el objeto. Y por eso te esta cagando, porque el Id de tus tablas son string, y vos usas int porque los generas aleatoriamente. Que gana no?

            if (id != cable.IdPer)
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
                    if (!_context.PerifericoTable.Any(e => e.IdPer == cable.IdPer))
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

        // GET: CableController/Delete/5
        public async Task<IActionResult> Delete(string? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var producto = await _context.PerifericoTable
                .FirstOrDefaultAsync(m => m.IdPer == id);

            if (producto == null)
            {
                return NotFound();
            }

            return View(producto);
        }

        // POST: CableController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id, IFormCollection collection)
        {
            var producto = await _context.PerifericoTable.FindAsync(id);
            _context.PerifericoTable.Remove(producto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        #region Verificacion

        [AcceptVerbs("GET", "POST")]
        public IActionResult Verificacion(string url, string IdPer)
        {
            // Buscar si ya existe otra entrada con la misma URL, pero con un ID diferente al actual
            var existe = _context.PerifericoTable
                .Any(c => c.Url == url && c.IdPer != IdPer); // <-- IGNORA el registro actual

            if (existe)
            {
                return Json($"La URL '{url}' ya está en uso por otro registro.");
            }

            return Json(true); // <-- Todo bien, puede seguir
        }

        #endregion
    }
}
