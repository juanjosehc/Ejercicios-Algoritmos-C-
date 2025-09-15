using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarteleraCine.Models
{
    public class Pelicula
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(100)]
        public required string Titulo { get; set; }

        [Required(ErrorMessage = "La sinopsis es obligatoria")]
        public required string Sinopsis { get; set; }

        [Required(ErrorMessage = "El director es obligatorio")]
        [StringLength(100)]
        public required string Director { get; set; }

        [Required(ErrorMessage = "El género es obligatorio")]
        [StringLength(50)]
        public required string Genero { get; set; }

        [Display(Name = "URL del Póster")]
        [Url(ErrorMessage = "Debe ser una URL válida")]
        public string? PosterURL { get; set; }

        // Propiedad de navegación: una película puede tener muchas calificaciones
        public virtual ICollection<Calificacion> Calificaciones { get; set; } = new List<Calificacion>();

        // Propiedad no mapeada para mostrar el promedio de calificación
        [NotMapped]
        public double CalificacionPromedio { get; set; }
    }
}
