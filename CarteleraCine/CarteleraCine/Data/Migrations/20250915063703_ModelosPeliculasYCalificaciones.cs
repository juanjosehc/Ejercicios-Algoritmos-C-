using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarteleraCine.Data.Migrations
{
    /// <inheritdoc />
    public partial class ModelosPeliculasYCalificaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Peliculas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titulo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Sinopsis = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Director = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Genero = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PosterURL = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Peliculas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Calificaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Puntuacion = table.Column<int>(type: "int", nullable: false),
                    PeliculaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Calificaciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Calificaciones_Peliculas_PeliculaId",
                        column: x => x.PeliculaId,
                        principalTable: "Peliculas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Peliculas",
                columns: new[] { "Id", "Director", "Genero", "PosterURL", "Sinopsis", "Titulo" },
                values: new object[,]
                {
                    { 1, "Francis Ford Coppola", "Crimen", "https://placehold.co/300x450/000000/FFFFFF?text=El+Padrino", "El envejecido patriarca de una dinastía del crimen organizado transfiere el control de su imperio clandestino a su reacio hijo.", "El Padrino" },
                    { 2, "Frank Darabont", "Drama", "https://placehold.co/300x450/1a1a1a/FFFFFF?text=Sueño+de+Fuga", "Dos hombres encarcelados establecen un vínculo a lo largo de varios años, encontrando consuelo y una eventual redención a través de actos de decencia común.", "Sueño de Fuga" },
                    { 3, "Christopher Nolan", "Acción", "https://placehold.co/300x450/333333/FFFFFF?text=El+Caballero+de+la+Noche", "Cuando la amenaza conocida como el Joker causa estragos y caos en Gotham, Batman debe aceptar una de las mayores pruebas psicológicas y físicas para luchar contra la injusticia.", "El Caballero de la Noche" },
                    { 4, "Quentin Tarantino", "Crimen", "https://placehold.co/300x450/555555/FFFFFF?text=Pulp+Fiction", "Las vidas de dos sicarios, un boxeador, la esposa de un gángster y un par de bandidos se entrelazan en cuatro historias de violencia y redención.", "Pulp Fiction" },
                    { 5, "Robert Zemeckis", "Drama", "https://placehold.co/300x450/777777/FFFFFF?text=Forrest+Gump", "Las presidencias de Kennedy y Johnson, Vietnam, Watergate y otros eventos históricos se desarrollan desde la perspectiva de un hombre de Alabama con un coeficiente intelectual de 75.", "Forrest Gump" },
                    { 6, "Christopher Nolan", "Ciencia Ficción", "https://placehold.co/300x450/999999/FFFFFF?text=El+Origen", "A un ladrón que roba secretos corporativos a través del uso de la tecnología de compartir sueños se le da la tarea inversa de plantar una idea en la mente de un director ejecutivo.", "El Origen" },
                    { 7, "David Fincher", "Drama", "https://placehold.co/300x450/bbbbbb/000000?text=El+club+de+la+pelea", "Un oficinista insomne y un fabricante de jabones forman un club de lucha clandestino que se convierte en algo mucho más grande.", "El club de la pelea" },
                    { 8, "Hermanas Wachowski", "Ciencia Ficción", "https://placehold.co/300x450/dddddd/000000?text=Matrix", "Un hacker informático descubre que su mundo es una simulación y se une a una rebelión.", "Matrix" },
                    { 9, "Peter Jackson", "Fantasía", "https://placehold.co/300x450/cccccc/000000?text=ESDLA", "Un humilde Hobbit de la Comarca y ocho compañeros se embarcan en un viaje para destruir el poderoso Anillo Único y salvar la Tierra Media del Señor Oscuro Sauron.", "El Señor de los Anillos: La Comunidad del Anillo" },
                    { 10, "Irvin Kershner", "Ciencia Ficción", "https://placehold.co/300x450/aaaaaa/FFFFFF?text=Star+Wars+V", "Después de que los Rebeldes son brutalmente vencidos por el Imperio en el planeta helado Hoth, Luke Skywalker comienza a entrenar con el Maestro Yoda.", "Star Wars: Episodio V - El Imperio Contraataca" },
                    { 11, "Christopher Nolan", "Ciencia Ficción", "https://placehold.co/300x450/888888/FFFFFF?text=Interestelar", "Un equipo de exploradores viaja a través de un agujero de gusano en el espacio en un intento de asegurar la supervivencia de la humanidad.", "Interestelar" },
                    { 12, "Bong Joon Ho", "Suspenso", "https://placehold.co/300x450/666666/FFFFFF?text=Parásitos", "La codicia y la discriminación de clase amenazan la recién formada relación simbiótica entre la rica familia Park y el indigente clan Kim.", "Parásitos" },
                    { 13, "Hayao Miyazaki", "Animación", "https://placehold.co/300x450/444444/FFFFFF?text=El+viaje+de+Chihiro", "Durante la mudanza de su familia a los suburbios, una niña de 10 años deambula por un mundo gobernado por dioses, brujas y espíritus, y donde los humanos se convierten en bestias.", "El viaje de Chihiro" },
                    { 14, "Damien Chazelle", "Musical", "https://placehold.co/300x450/222222/FFFFFF?text=La+La+Land", "Mientras persiguen sus sueños en Los Ángeles, un pianista de jazz y una aspirante a actriz se enamoran, pero sus ambiciones amenazan con separarlos.", "La La Land" },
                    { 15, "Ridley Scott", "Acción", "https://placehold.co/300x450/0f0f0f/FFFFFF?text=Gladiador", "Un general romano traicionado y su familia asesinada por el corrupto hijo de un emperador llega a Roma como un gladiador para buscar venganza.", "Gladiador" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Calificaciones_PeliculaId",
                table: "Calificaciones",
                column: "PeliculaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Calificaciones");

            migrationBuilder.DropTable(
                name: "Peliculas");
        }
    }
}
