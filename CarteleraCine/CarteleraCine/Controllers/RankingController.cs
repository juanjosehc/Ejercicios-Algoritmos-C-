using CarteleraCine.Data;
using CarteleraCine.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarteleraCine.Controllers
{
    public class RankingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RankingController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Ranking
        // Solo los usuarios que han iniciado sesión pueden ver esta página.
        [Authorize]
        public async Task<IActionResult> Index()
        {
            var ranking = await _context.Peliculas
                // Nos aseguramos de que la película tenga al menos una calificación
                .Where(p => p.Calificaciones.Any())
                .Select(p => new RankingViewModel
                {
                    Titulo = p.Titulo,
                    PosterUrl = p.PosterURL,
                    // Calculamos el promedio de las calificaciones
                    CalificacionPromedio = p.Calificaciones.Average(c => c.Puntuacion),
                    // Contamos cuántos votos tiene
                    TotalVotos = p.Calificaciones.Count()
                })
                // Ordenamos por la calificación más alta primero
                .OrderByDescending(p => p.CalificacionPromedio)
                // Como desempate, la que tenga más votos va primero
                .ThenByDescending(p => p.TotalVotos)
                // Tomamos solo las 5 mejores
                .Take(5)
                .ToListAsync();

            return View(ranking);
        }
    }
}

