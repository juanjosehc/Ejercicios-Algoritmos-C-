using CarteleraCine.Data;
using CarteleraCine.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList;


namespace CarteleraCine.Controllers
{
    public class CarteleraController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CarteleraController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Cartelera
        public async Task<IActionResult> Index(string busqueda, string genero, int? page)
        {
            // Consulta base de películas
            var peliculasQuery = _context.Peliculas.AsQueryable();

            // Filtrado por búsqueda de título
            if (!String.IsNullOrEmpty(busqueda))
            {
                peliculasQuery = peliculasQuery.Where(p => p.Titulo.Contains(busqueda));
            }

            // Filtrado por género
            if (!String.IsNullOrEmpty(genero))
            {
                peliculasQuery = peliculasQuery.Where(p => p.Genero == genero);
            }

            // Obtener la lista de géneros para el dropdown de filtro
            ViewBag.Generos = await _context.Peliculas
                                    .Select(p => p.Genero)
                                    .Distinct()
                                    .OrderBy(g => g)
                                    .ToListAsync();

            // Guardar los valores de filtro actuales para mantenerlos en la vista
            ViewBag.BusquedaActual = busqueda;
            ViewBag.GeneroActual = genero;

            // Paginación de resultados
            int pageSize = 6; // Películas por página
            int pageNumber = (page ?? 1);

            var pagedPeliculas = await peliculasQuery.OrderBy(p => p.Titulo).ToPagedListAsync(pageNumber, pageSize);

            return View(pagedPeliculas);
        }

        // POST: Cartelera/Calificar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Calificar(int peliculaId, int puntuacion)
        {
            if (puntuacion < 1 || puntuacion > 5)
            {
                TempData["Error"] = "La calificación no es válida.";
                return RedirectToAction(nameof(Index));
            }

            var calificacion = new Calificacion
            {
                PeliculaId = peliculaId,
                Puntuacion = puntuacion
            };

            _context.Calificaciones.Add(calificacion);
            await _context.SaveChangesAsync();

            TempData["Success"] = "¡Gracias por tu calificación!";
            return RedirectToAction(nameof(Index));
        }
    }
}
