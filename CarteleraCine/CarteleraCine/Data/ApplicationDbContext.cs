using CarteleraCine.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CarteleraCine.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Agregar los DbSet para los nuevos modelos
        public DbSet<Pelicula> Peliculas { get; set; }
        public DbSet<Calificacion> Calificaciones { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Sembrado de datos (Data Seeding)
            builder.Entity<Pelicula>().HasData(
                new Pelicula { Id = 1, Titulo = "El Padrino", Sinopsis = "El envejecido patriarca de una dinastía del crimen organizado transfiere el control de su imperio clandestino a su reacio hijo.", Director = "Francis Ford Coppola", Genero = "Crimen", PosterURL = "https://placehold.co/300x450/000000/FFFFFF?text=El+Padrino" },
                new Pelicula { Id = 2, Titulo = "Sueño de Fuga", Sinopsis = "Dos hombres encarcelados establecen un vínculo a lo largo de varios años, encontrando consuelo y una eventual redención a través de actos de decencia común.", Director = "Frank Darabont", Genero = "Drama", PosterURL = "https://placehold.co/300x450/1a1a1a/FFFFFF?text=Sueño+de+Fuga" },
                new Pelicula { Id = 3, Titulo = "El Caballero de la Noche", Sinopsis = "Cuando la amenaza conocida como el Joker causa estragos y caos en Gotham, Batman debe aceptar una de las mayores pruebas psicológicas y físicas para luchar contra la injusticia.", Director = "Christopher Nolan", Genero = "Acción", PosterURL = "https://placehold.co/300x450/333333/FFFFFF?text=El+Caballero+de+la+Noche" },
                new Pelicula { Id = 4, Titulo = "Pulp Fiction", Sinopsis = "Las vidas de dos sicarios, un boxeador, la esposa de un gángster y un par de bandidos se entrelazan en cuatro historias de violencia y redención.", Director = "Quentin Tarantino", Genero = "Crimen", PosterURL = "https://placehold.co/300x450/555555/FFFFFF?text=Pulp+Fiction" },
                new Pelicula { Id = 5, Titulo = "Forrest Gump", Sinopsis = "Las presidencias de Kennedy y Johnson, Vietnam, Watergate y otros eventos históricos se desarrollan desde la perspectiva de un hombre de Alabama con un coeficiente intelectual de 75.", Director = "Robert Zemeckis", Genero = "Drama", PosterURL = "https://placehold.co/300x450/777777/FFFFFF?text=Forrest+Gump" },
                new Pelicula { Id = 6, Titulo = "El Origen", Sinopsis = "A un ladrón que roba secretos corporativos a través del uso de la tecnología de compartir sueños se le da la tarea inversa de plantar una idea en la mente de un director ejecutivo.", Director = "Christopher Nolan", Genero = "Ciencia Ficción", PosterURL = "https://placehold.co/300x450/999999/FFFFFF?text=El+Origen" },
                new Pelicula { Id = 7, Titulo = "El club de la pelea", Sinopsis = "Un oficinista insomne y un fabricante de jabones forman un club de lucha clandestino que se convierte en algo mucho más grande.", Director = "David Fincher", Genero = "Drama", PosterURL = "https://placehold.co/300x450/bbbbbb/000000?text=El+club+de+la+pelea" },
                new Pelicula { Id = 8, Titulo = "Matrix", Sinopsis = "Un hacker informático descubre que su mundo es una simulación y se une a una rebelión.", Director = "Hermanas Wachowski", Genero = "Ciencia Ficción", PosterURL = "https://placehold.co/300x450/dddddd/000000?text=Matrix" },
                new Pelicula { Id = 9, Titulo = "El Señor de los Anillos: La Comunidad del Anillo", Sinopsis = "Un humilde Hobbit de la Comarca y ocho compañeros se embarcan en un viaje para destruir el poderoso Anillo Único y salvar la Tierra Media del Señor Oscuro Sauron.", Director = "Peter Jackson", Genero = "Fantasía", PosterURL = "https://placehold.co/300x450/cccccc/000000?text=ESDLA" },
                new Pelicula { Id = 10, Titulo = "Star Wars: Episodio V - El Imperio Contraataca", Sinopsis = "Después de que los Rebeldes son brutalmente vencidos por el Imperio en el planeta helado Hoth, Luke Skywalker comienza a entrenar con el Maestro Yoda.", Director = "Irvin Kershner", Genero = "Ciencia Ficción", PosterURL = "https://placehold.co/300x450/aaaaaa/FFFFFF?text=Star+Wars+V" },
                new Pelicula { Id = 11, Titulo = "Interestelar", Sinopsis = "Un equipo de exploradores viaja a través de un agujero de gusano en el espacio en un intento de asegurar la supervivencia de la humanidad.", Director = "Christopher Nolan", Genero = "Ciencia Ficción", PosterURL = "https://placehold.co/300x450/888888/FFFFFF?text=Interestelar" },
                new Pelicula { Id = 12, Titulo = "Parásitos", Sinopsis = "La codicia y la discriminación de clase amenazan la recién formada relación simbiótica entre la rica familia Park y el indigente clan Kim.", Director = "Bong Joon Ho", Genero = "Suspenso", PosterURL = "https://placehold.co/300x450/666666/FFFFFF?text=Parásitos" },
                new Pelicula { Id = 13, Titulo = "El viaje de Chihiro", Sinopsis = "Durante la mudanza de su familia a los suburbios, una niña de 10 años deambula por un mundo gobernado por dioses, brujas y espíritus, y donde los humanos se convierten en bestias.", Director = "Hayao Miyazaki", Genero = "Animación", PosterURL = "https://placehold.co/300x450/444444/FFFFFF?text=El+viaje+de+Chihiro" },
                new Pelicula { Id = 14, Titulo = "La La Land", Sinopsis = "Mientras persiguen sus sueños en Los Ángeles, un pianista de jazz y una aspirante a actriz se enamoran, pero sus ambiciones amenazan con separarlos.", Director = "Damien Chazelle", Genero = "Musical", PosterURL = "https://placehold.co/300x450/222222/FFFFFF?text=La+La+Land" },
                new Pelicula { Id = 15, Titulo = "Gladiador", Sinopsis = "Un general romano traicionado y su familia asesinada por el corrupto hijo de un emperador llega a Roma como un gladiador para buscar venganza.", Director = "Ridley Scott", Genero = "Acción", PosterURL = "https://placehold.co/300x450/0f0f0f/FFFFFF?text=Gladiador" }
            );
        }
    }
}
