namespace CarteleraCine.ViewModels
{
    // Esta clase nos ayuda a pasar solo los datos que necesitamos para la vista del ranking.
    public class RankingViewModel
    {
        public string Titulo { get; set; }
        public string? PosterUrl { get; set; }
        public double CalificacionPromedio { get; set; }
        public int TotalVotos { get; set; }
    }
}
