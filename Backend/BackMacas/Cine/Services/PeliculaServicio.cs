using Cine.Models;
using Cine.Repository;
using NuGet.Protocol.Core.Types;

namespace Cine.Services
{
    public class PeliculaServicio : IPeliculaServicio
    {
        private readonly IPeliculaRep _repository;

        public PeliculaServicio(IPeliculaRep repository)
        {
            _repository = repository;
        }
        public async Task ActualizarPelicula(int id, PeliculaDto peliculadt)
        {
            var pelicula = await _repository.PeliculaId(id);

            if (pelicula == null)
                throw new Exception("Película no encontrada");


            pelicula.nombre = peliculadt.nombre;
            pelicula.duracion = peliculadt.duracion;

            await _repository.UpdatePelicula(pelicula);
        }



        public async Task CrearPelicula(PeliculaDto peliculadt)
        {
            if (string.IsNullOrEmpty(peliculadt.nombre))
                throw new Exception("El nombre es obligatorio");
            if (peliculadt.duracion < 0) throw new Exception("La pelicula debe durar mas de 1 minuto");

            var pelicula = new Pelicula
            {
                id_pelicula = peliculadt.id_pelicula,//esto no
                nombre = peliculadt.nombre,
                duracion = peliculadt.duracion,
                estado = "activa"
            };

            await _repository.CrearPelicula(pelicula);
        }

        public async Task EliminarPelicula(int id)
        {
            var pelicula = await _repository.PeliculaId(id);

            if (pelicula == null)
                throw new Exception("Película no encontrada");

            pelicula.estado = "inactiva";

            await _repository.UpdatePelicula(pelicula);
        }

        public async Task<PeliculaDto?> PeliculaId(int id)
        {
            var pelicula = await _repository.PeliculaId(id);

            if (pelicula == null)
                return null;

            return new PeliculaDto
            {
                id_pelicula = pelicula.id_pelicula,
                nombre = pelicula.nombre,
                duracion = pelicula.duracion
            };
        }

        public async Task<List<PeliculaDto>> GetPeliculas()
        {
            var peliculas = await _repository.ListPelis();

            return peliculas.Select(p => new PeliculaDto
            {
                id_pelicula = p.id_pelicula,//esto es
                nombre = p.nombre,
                duracion = p.duracion,
                estado = p.estado
            }).ToList();
        }
        public async Task<List<PeliculaDto>> BuscarPorNombre(string nombre)
        {
            var peliculas = await _repository.BuscarPorNombre(nombre);

            return peliculas.Select(p => new PeliculaDto
            {
                nombre = p.nombre,
                duracion = p.duracion,
                estado = p.estado
            }).ToList();
        }
        public async Task<List<pelicula_salacineDto>> ObtenerPorFecha(DateOnly fecha)
        {
            if (fecha == default)
                throw new Exception("Fecha inválida");

            var data = await _repository.ObtenerPorFecha(fecha);

            return data.Select(p => new pelicula_salacineDto
            {
                id_pelicula = p.id_pelicula,
                id_salacine = p.id_salacine,
                fecha_publicacion = p.fecha_publicacion
            }).ToList();
        }
    }
}
