using Cine.Models;

namespace Cine.Services
{
    public interface ISalaCineServ
    {
        Task<List<sala_cineDto>> GetSalas();
        Task CrearSala(sala_cineDto sala);
        Task ActualizarSala(int id, sala_cineDto sala);
        Task EliminarSala(int id);
        Task<string> ValidarSala(string nombreSala);
    }
}
