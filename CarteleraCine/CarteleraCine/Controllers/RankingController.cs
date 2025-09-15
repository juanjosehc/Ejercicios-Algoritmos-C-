using CarteleraCine.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarteleraCine.Controllers
{
    [Authorize] // Esta anotación restringe el acceso solo a usuarios autenticados
    public class RankingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RankingController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var ranking = await _context.Peliculas
                // Asegurarse de que solo se consideren películas con al menos una calificación
                .Where(p => p.Calificaciones.Any())
                .Select(p => new
                {
                    Pelicula = p,
                    CalificacionPromedio = p.Calificaciones.Average(c => c.Puntuacion)
                })
                .OrderByDescending(p => p.CalificacionPromedio)
                .Take(5)
                .ToListAsync();

            // Asignar el promedio calculado a la propiedad no mapeada del modelo Pelicula
            var peliculasConRanking = ranking.Select(r => {
                r.Pelicula.CalificacionPromedio = r.CalificacionPromedio;
                return r.Pelicula;
            }).ToList();

            return View(peliculasConRanking);
        }
    }
}
