namespace Cine.Models
{
    public class PeliculaDto
    {
        public int id_pelicula { get; set; }
        public string nombre { get; set; } = null!;
        public int duracion { get; set; }
        public string? estado { get; set; }
    }
}
