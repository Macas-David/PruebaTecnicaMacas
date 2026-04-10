using Cine.Models;

namespace Cine.Repository
{
    public interface ISalaCineRep
    {
        Task<List<sala_cine>> ListSalas();
        Task<sala_cine?> SalaId(int id);
        Task CrearSala(sala_cine sala);
        Task UpdateSala(sala_cine sala);
        Task DeleteSala(int id);
        Task<int> ContarPeliculasPorSala(int idSala);
        Task<sala_cine?> SalaNombre(string nombre);
    }
}
