namespace Cine.Models
{
    public class pelicula_salacineDto
    {
        public int id_pelisala { get; set; }
        public int id_salacine { get; set; }
        public int id_pelicula { get; set; }
        public DateOnly fecha_publicacion { get; set; }
        public DateOnly? fecha_fin { get; set; }
    }
}
