using Cine.Models;

namespace Cine.Services
{
    public interface IPeliculaServicio
    {
        Task<List<PeliculaDto>> GetPeliculas();
        Task<PeliculaDto?> PeliculaId(int id);
        Task CrearPelicula(PeliculaDto pelicula);
        Task ActualizarPelicula(int id, PeliculaDto pelicula);
        Task EliminarPelicula(int id);

        Task<List<PeliculaDto>> BuscarPorNombre(string nombre);
        Task<List<pelicula_salacineDto>> ObtenerPorFecha(DateOnly fecha);
    }
}
