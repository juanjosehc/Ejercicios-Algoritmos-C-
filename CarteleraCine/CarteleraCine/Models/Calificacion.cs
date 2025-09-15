using System.ComponentModel.DataAnnotations;

namespace CarteleraCine.Models
{
    public class Calificacion
    {
        public int Id { get; set; }

        [Range(1, 5, ErrorMessage = "La puntuación debe estar entre 1 y 5")]
        public int Puntuacion { get; set; }

        // Clave foránea para la película
        public int PeliculaId { get; set; }

        // Propiedad de navegación hacia la película
        public virtual Pelicula? Pelicula { get; set; }
    }
}
