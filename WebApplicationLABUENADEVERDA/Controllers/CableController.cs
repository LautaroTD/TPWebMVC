using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Linq;
using WebApplicationLABUENADEVERDA.Models;
using WebApplicationLABUENADEVERDA.ViewModels;


namespace WebApplicationLABUENADEVERDA.Controllers
{
    public class CableController : Controller
    {
        private readonly ctDBContext _context;
        
        public CableController(ctDBContext context)
        {
            _context = context;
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
        public async Task<IActionResult> Createsuperior([Bind("IdCab,NombreCab,PrecioCab,Url,Descripcion,Publicador")] CableTable cable)
        {
            if (_context.CableTable.Any(c => c.IdCab == cable.IdCab))
            {
                ModelState.AddModelError("IdCab", "El Id ya existe en la base de datos.");
            }

            if (_context.CableTable.Any(c => c.Publicador == cable.Publicador))
            {
                ModelState.AddModelError("IdCab", "El Id ya existe en la base de datos.");
            } 
            else if(cable.Publicador.IsNullOrEmpty())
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
            return View(new CableTable());
        }

        // POST: CableController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdCab,NombreCab,PrecioCab,Url,Descripcion,Publicador")] CableTable cable)
        {
            if (_context.CableTable.Any(c => c.IdCab == cable.IdCab))
            {
                ModelState.AddModelError("IdCab", "El Id ya existe en la base de datos.");
            }

            cable.Publicador = User.Identity.Name;

            if (ModelState.IsValid)
            {
                _context.Add(cable);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            } else
            {
                var errores = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            }

                return View(cable);
        }

        // GET: CableController/Edit/5
        [Authorize(Policy = "EditarPublicacionesPolicy")]
        public async Task<IActionResult> Edit(string id)
        {
            //NOOO MAL NENE, la ruta PUEDE ser un string, como lo tenes aca.
            //tip: si quere pasar una variable del edit get (este) al edit post (el otro), tenes que agregarla en el formulario, las variables de aca se pasan al formulario, las que no se declaran en el formulario se pierden.
            //la linea 'var cable = await _context.CableTable.FindAsync(id);' no te estuvo funcionando porque id es ENTERO y IdCab es STRING. creo. y como las rutas son en int olvidate, cagate. pto. tene que transformarlas si o si.


            var cable = await _context.CableTable.FindAsync(id);
            if (cable == null)
            {
                return NotFound();
            }
            return View(cable);
        }

        // POST: CableController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, CableTable cable)
        { //Nota CLAVE: la parte de "int id" viene de la RUTA del /CableController/Edit/numero, NO del formulario. de eso viene el objeto. Y por eso te esta cagando, porque el Id de tus tablas son string, y vos usas int porque los generas aleatoriamente. Que gana no?


            if (id != cable.IdCab)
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
                    if (!_context.CableTable.Any(e => e.IdCab == cable.IdCab))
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

            var producto = await _context.CableTable
                .FirstOrDefaultAsync(m => m.IdCab == id);
            
            if(producto == null)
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
            var producto = await _context.CableTable.FindAsync(id);
            _context.CableTable.Remove(producto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        #region Verificacion

        [AcceptVerbs("GET", "POST")]
        public IActionResult Verificacion(string url, string idCab)
        {
            // Buscar si ya existe otra entrada con la misma URL, pero con un ID diferente al actual
            var existe = _context.CableTable
                .Any(c => c.Url == url && c.IdCab != idCab); // <-- IGNORA el registro actual

            if (existe)
            {
                return Json($"La URL '{url}' ya está en uso por otro registro.");
            }

            return Json(true); // <-- Todo bien, puede seguir
        }

        #endregion

        public async Task<IActionResult> Index(int pagina = 1, int gruposPorPagina = 5)
        {
            var grupos = await _context.CableTable
                .Select(c => c.NombreCab)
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
            var registros = await _context.CableTable.ToListAsync()
                .Where(r => r.NombreCab == grupo)
                .ToList();
            */

            var lista = await _context.CableTable.ToListAsync();
            var registros = lista
                .Where(r => r.NombreCab == grupo)
                .ToList();

            int totalPaginas = (int)Math.Ceiling((double)registros.Count / registrosPorPagina);

            var registrosPagina = registros
                .Skip((pagina - 1) * registrosPorPagina)
                .Take(registrosPorPagina)
                .ToList();


            var modelo = new GrupoPaginado<CableTable>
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
            var registros = await _context.CableTable
                .Where(c => c.NombreCab == nombre)
                .Skip((pagina - 1) * registrosPorPagina)
                .Take(registrosPorPagina)
                .ToListAsync();

            int total = await _context.CableTable.CountAsync(c => c.NombreCab == nombre);
            int totalPaginas = (int)Math.Ceiling((double)total / registrosPorPagina);

            var vm = new SubTablaViewModel<CableTable>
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
