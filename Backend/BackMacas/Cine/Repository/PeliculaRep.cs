using Cine.Contexts;
using Cine.Models;
using Microsoft.EntityFrameworkCore;

namespace Cine.Repository
{
    public class PeliculaRep :IPeliculaRep
    {

        private readonly CineContext _context;

        public PeliculaRep(CineContext context)
        {
            _context = context;
        }
        public async Task CrearPelicula(Pelicula pelicula)
        {
            await _context.Peliculas.AddAsync(pelicula);
            await _context.SaveChangesAsync();
        }

        public async Task UpdatePelicula(Pelicula pelicula)
        {
            _context.Peliculas.Update(pelicula);
            await _context.SaveChangesAsync();
        }

        public async Task<Pelicula?> PeliculaId(int id)
        {
            return await _context.Peliculas.IgnoreQueryFilters().FirstOrDefaultAsync(p => p.id_pelicula == id);//odk query
        }

        public async Task DeletePelicula(int id)
        {
            var peliculaselect = await PeliculaId(id);

            if (peliculaselect != null)
            {
                peliculaselect.estado = "inactiva";
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Pelicula>> ListPelis()
        {
            return await _context.Peliculas.ToListAsync();
        }

        public async Task<List<pelicula_salacine>> ObtenerPorFecha(DateOnly fecha)
        {
            return await _context.pelicula_salacines
            .Where(p => p.fecha_publicacion == fecha)
            .ToListAsync();
        }

        public async Task<List<Pelicula>> BuscarPorNombre(string nombre)
        {
            return await _context.Peliculas
            .Where(p => p.nombre.Contains(nombre)).ToListAsync();
        }
    }
}
