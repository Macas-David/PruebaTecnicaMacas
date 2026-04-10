using Cine.Models;
using Cine.Repository;
using NuGet.Protocol.Core.Types;

namespace Cine.Services
{
    public class SalaCineServicio :ISalaCineServ
    {
        private readonly ISalaCineRep _repository;
        public SalaCineServicio(ISalaCineRep repository)
        {
            _repository = repository;
        }
        public async Task<List<sala_cineDto>> GetSalas()
        {
            var salas = await _repository.ListSalas();

            return salas.Select(p => new sala_cineDto
            {
                id_sala = p.id_sala,
                nombre = p.nombre,
                estado = p.estado
            }).ToList();
        }
        public async Task CrearSala(sala_cineDto sala)
        {
            if (string.IsNullOrEmpty(sala.nombre))
                throw new Exception("El nombre es obligatorio");
            var salanueva = new sala_cine
            {
                //id_sala = sala.id_sala,
                nombre = sala.nombre,
                estado = "activa"
            };
            await _repository.CrearSala(salanueva);
        }
        public async Task ActualizarSala(int id, sala_cineDto saladt)
        {
            var sala = await _repository.SalaId(id);

            if (sala == null)
                throw new Exception("Sala no encontrada");

            sala.nombre = saladt.nombre;

            await _repository.UpdateSala(sala);
        }
        public async Task EliminarSala(int id)
        {
            var sala = await _repository.SalaId(id);
            if (sala == null)
                throw new Exception("Sala no encontrada");
            sala.estado = "inactiva";
            await _repository.UpdateSala(sala);
        }

        public async Task<string> ValidarSala(string nombreSala)
        {
            var sala = await _repository.SalaNombre(nombreSala);

            if (sala == null)
                return "Sala no encontrada";

            var totalPeliculas = await _repository.ContarPeliculasPorSala(sala.id_sala);

            if (totalPeliculas < 3)
                return "Sala disponible";

            if (totalPeliculas >= 3 && totalPeliculas <= 5)
                return $"Sala con {totalPeliculas} películas asignadas";

            return "Sala no disponible";
        }
    }

}
