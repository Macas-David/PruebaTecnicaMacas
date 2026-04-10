using Cine.Contexts;
using Cine.Models;
using Microsoft.EntityFrameworkCore;

namespace Cine.Repository
{
    public class SalaCineRep :ISalaCineRep
    {
        private readonly CineContext _context;

        public SalaCineRep(CineContext context)
        {
            _context = context;
        }

        public async Task<List<sala_cine>> ListSalas()
        {
            return await _context.sala_cines.ToListAsync();
        }
        public async Task CrearSala(sala_cine sala)
        {
            await _context.sala_cines.AddAsync(sala);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateSala(sala_cine sala)
        {
            _context.sala_cines.Update(sala);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteSala(int id)
        {
            var salaselect = await SalaId(id);

            if (salaselect != null)
            {
                salaselect.estado = "inactiva";
                await _context.SaveChangesAsync();
            }
        }
        public async Task<sala_cine?> SalaId(int id)
        {
            return await _context.sala_cines.FirstOrDefaultAsync(p => p.id_sala == id);
        }

        public async Task<sala_cine?> SalaNombre(string nombre)
        {
            return await _context.sala_cines
           .FirstOrDefaultAsync(s => s.nombre == nombre);
        }
        public async Task<int> ContarPeliculasPorSala(int idSala)
        {
            return await _context.pelicula_salacines
                        .CountAsync(p => p.id_salacine == idSala);
        }
    }
}
