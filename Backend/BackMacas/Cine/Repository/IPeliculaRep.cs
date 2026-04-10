using Cine.Models;

namespace Cine.Repository
{
    public interface IPeliculaRep
    {
        Task<List<Pelicula>> ListPelis();
        Task<Pelicula?> PeliculaId(int id);
        Task CrearPelicula(Pelicula pelicula);
        Task UpdatePelicula(Pelicula pelicula);
        Task DeletePelicula(int id);
        Task<List<Pelicula>> BuscarPorNombre(string nombre);
        Task<List<pelicula_salacine>> ObtenerPorFecha(DateOnly fecha);
    }
}
