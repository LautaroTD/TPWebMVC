using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using WebApplicationLABUENADEVERDA.Models;
using WebApplicationLABUENADEVERDA.ViewModels;

namespace WebApplicationLABUENADEVERDA.Controllers
{
    public class ComponenteController : Controller
    {
        private readonly ctDBContext _context;
        // GET: ComponenteController
        public ComponenteController(ctDBContext context)
        {
            _context = context;
        }

        // GET: CableController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: CableController/Create
        [Authorize(Policy = "CreatePublicacionesDefaultPolicy")]
        public IActionResult Create()
        {
            return View(new ComponenteTable());
        }

        // POST: CableController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdComp,NombreComp,PrecioComp,TipoComp,Url,Descripcion,Publicador")] ComponenteTable cable)
        {
            if (_context.ComponenteTable.Any(c => c.IdComp == cable.IdComp))
            {
                ModelState.AddModelError("IdComp", "El Id ya existe en la base de datos.");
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

        [Authorize(Policy = "CreatePublicacionesSuperiorPolicy")]
        public IActionResult Createsuperior()
        {
            return View(new ComponenteTable());
        }

        // POST: CableController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Createsuperior([Bind("IdCab,NombreComp,PrecioCab,Url,Descripcion,Publicador")] ComponenteTable cable)
        {
            if (_context.ComponenteTable.Any(c => c.IdComp == cable.IdComp))
            {
                ModelState.AddModelError("IdComp", "El Id ya existe en la base de datos.");
            }

            if (_context.ComponenteTable.Any(c => c.Publicador == cable.Publicador))
            {
                ModelState.AddModelError("IdCab", "El Id ya existe en la base de datos.");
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

        // GET: CableController/Edit/5
        [Authorize(Policy = "EditarPublicacionesPolicy")]
        public async Task<IActionResult> Edit(string id)
        {
            //tip: si quere pasar una variable del edit get (este) al edit post (el otro), tenes que agregarla en el formulario, las variables de aca se pasan al formulario, las que no se declaran en el formulario se pierden.
            //la linea 'var cable = await _context.ComponenteTable.FindAsync(id);' no te estuvo funcionando porque id es ENTERO y IdComp es STRING. creo. y como las rutas son en int olvidate, cagate. pto. tene que transformarlas si o si.

            var cable = await _context.ComponenteTable.FindAsync(id);
            if (cable == null)
            {
                return NotFound();
            }
            return View(cable);
        }

        // POST: CableController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, ComponenteTable cable)
        { 

            if (id != cable.IdComp)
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
                    if (!_context.ComponenteTable.Any(e => e.IdComp == cable.IdComp))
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

            var producto = await _context.ComponenteTable
                .FirstOrDefaultAsync(m => m.IdComp == id);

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
            var producto = await _context.ComponenteTable.FindAsync(id);
            _context.ComponenteTable.Remove(producto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        #region Verificacion

        [AcceptVerbs("GET", "POST")]
        public IActionResult Verificacion(string url, string IdComp)
        {
            // Buscar si ya existe otra entrada con la misma URL, pero con un ID diferente al actual
            var existe = _context.ComponenteTable
                .Any(c => c.Url == url && c.IdComp != IdComp); // <-- IGNORA el registro actual

            if (existe)
            {
                return Json($"La URL '{url}' ya está en uso por otro registro.");
            }

            return Json(true); // <-- Todo bien, puede seguir
        }

        #endregion


        public async Task<IActionResult> Index(int pagina = 1, int gruposPorPagina = 5)
        {
            var grupos = await _context.ComponenteTable //linea dinamica
                .Select(c => c.NombreComp) //linea dinamica
                .Distinct()
                .OrderBy(n => n)
                .ToListAsync();

            int totalPaginas = (int)Math.Ceiling((double)grupos.Count / gruposPorPagina);
            var gruposPagina = grupos
                .Skip((pagina - 1) * gruposPorPagina)
                .Take(gruposPorPagina)
                .ToList();

            var modelo = new MainViewModel
            {
                Grupos = gruposPagina,
                PaginaActual = pagina,
                TotalPaginas = totalPaginas
            };

            return View(modelo);
        }


        //registrosPorPagina: cuantos registros mostrara cada pagina de las tablas inferiores
        public async Task<PartialViewResult> TablaInferior(string grupo, int pagina = 1, int registrosPorPagina = 5)
        {
            /* 
             //Esto esta mal, no podes usar .Where directamente en una tarea Async
            var registros = await _context.ComponenteTable.ToListAsync()
                .Where(r => r.NombreComp == grupo)
                .ToList();
            */

            var lista = await _context.ComponenteTable.ToListAsync(); //linea dinamica
            var registros = lista
                .Where(r => r.NombreComp == grupo) //linea dinamica
                .ToList();

            int totalPaginas = (int)Math.Ceiling((double)registros.Count / registrosPorPagina);

            var registrosPagina = registros
                .Skip((pagina - 1) * registrosPorPagina)
                .Take(registrosPorPagina)
                .ToList();


            var modelo = new GrupoPaginado<ComponenteTable> //linea dinamica
            {
                NombreGrupo = grupo,
                PaginaActual = pagina,
                TotalPaginas = totalPaginas,
                RegistrosPagina = registrosPagina
            };

            return PartialView("_TablaInferior", modelo); //asi devuelve a la vista partial en vez de a la vista normal. para dividir las cosas.
        }

        public async Task<PartialViewResult> SubTabla(string nombre, int pagina = 1, int registrosPorPagina = 5)
        {
            var registros = await _context.ComponenteTable //linea dinamica
                .Where(c => c.NombreComp == nombre) //linea dinamica
                .Skip((pagina - 1) * registrosPorPagina)
                .Take(registrosPorPagina)
                .ToListAsync();

            int total = await _context.ComponenteTable.CountAsync(c => c.NombreComp == nombre); //linea dinamica
            int totalPaginas = (int)Math.Ceiling((double)total / registrosPorPagina);

            var vm = new SubTablaViewModel<ComponenteTable> //linea dinamica
            {
                NombreGrupo = nombre,
                RegistrosPagina = registros,
                PaginaActual = pagina,
                TotalPaginas = totalPaginas
            };

            return PartialView("_SubTabla", vm);
        }

    }
}
