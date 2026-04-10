using Cine.Contexts;
using Cine.Models;
using Cine.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cine.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CineController : ControllerBase
    {
        private readonly CineContext _context;
        private readonly IPeliculaServicio _servicio;
        private readonly ISalaCineServ _servicioSala;

        public CineController(CineContext context, IPeliculaServicio servicio,ISalaCineServ serviciosala)
        {
            _context = context;
            _servicio = servicio;
            _servicioSala = serviciosala;
        }

        [HttpGet]
        public async Task<ActionResult<List<PeliculaDto>>> GetListPeliculas()
        {
            var response = await _servicio.GetPeliculas();
            return Ok(response);
        }
        // GET: api/ListSalas
        [HttpGet("salas")]
        public async Task<ActionResult<List<sala_cineDto>>> GetListSalas()
        {
            var response = await _servicioSala.GetSalas();
            return Ok(response);
        }

        // GET: api/Peliculas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PeliculaDto>> GetPelicula(int id)
        {
            var pelicula = await _servicio.PeliculaId(id);

            if (pelicula == null)
            {
                return NotFound();
            }

            return Ok(pelicula);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarPeli(int id, [FromBody] PeliculaDto peliculadt)
        {
            if (peliculadt == null)
                return BadRequest("Los datos de la película son requeridos");

            try
            {
                await _servicio.ActualizarPelicula(id, peliculadt);
                return Ok(new { mensaje = "Película actualizada correctamente" });
            }
            catch (Exception ex) when (ex.Message.Contains("no encontrada"))
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult> CrearPeliculas(PeliculaDto pelicula)
        {
            if (pelicula == null)
                return BadRequest("Los datos de la película son requeridos");
            await _servicio.CrearPelicula(pelicula);
            return Ok("Pelicula creada");
        }

        // DELETE: api/Peliculas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePelicula(int id)
        {
            try
            {
                await _servicio.EliminarPelicula(id);
                return Ok(new { mensaje = "Película eliminada correctamente" });
            }
            catch (Exception ex) when (ex.Message.Contains("no encontrada"))
            {
                return NotFound(ex.Message);
            }
        }
        //-------ENDS SALAS
        [HttpPost("salas")]
        public async Task<ActionResult> CrearSala([FromBody] sala_cineDto sala)
        {
            if (sala == null)
                return BadRequest("Los datos de la sala son requeridos");

            try
            {
                await _servicioSala.CrearSala(sala);
                return Ok("Sala creada correctamente");
            }
            catch (Exception ex) when (ex.Message.Contains("obligatorio"))
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }

        [HttpPut("salas/{id}")]
        public async Task<IActionResult> ActualizarSala(int id, [FromBody] sala_cineDto saladt)
        {
            if (saladt == null)
                return BadRequest("Los datos de la sala son requeridos");

            try
            {
                await _servicioSala.ActualizarSala(id, saladt);
                return NoContent();
            }
            catch (Exception ex) when (ex.Message.Contains("no encontrada"))
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }

        [HttpDelete("salas/{id}")]
        public async Task<IActionResult> EliminarSala(int id)
        {
            try
            {
                await _servicioSala.EliminarSala(id);
                return Ok("Sala eliminada correctamente");
            }
            catch (Exception ex) when (ex.Message.Contains("no encontrada"))
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }

        //-------METODOS AGREGADOS
        [HttpGet("buscar")]
        public async Task<ActionResult<List<PeliculaDto>>> BuscarPorNombre([FromQuery] string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return BadRequest("El parámetro 'nombre' es requerido");

            var peliculas = await _servicio.BuscarPorNombre(nombre);
            return Ok(peliculas);
        }

        [HttpGet("por-fecha")]
        public async Task<ActionResult<List<pelicula_salacineDto>>> ObtenerPorFecha([FromQuery] DateOnly fecha)
        {
            if (fecha == default)
                return BadRequest("Debe proporcionar una fecha válida");

            var result = await _servicio.ObtenerPorFecha(fecha);
            return Ok(result);
        }

        [HttpGet("validar-sala")]
        public async Task<ActionResult<string>> ValidarSala([FromQuery] string nombreSala)
        {
            if (string.IsNullOrWhiteSpace(nombreSala))
                return BadRequest("El nombre de la sala es requerido");

            var resultado = await _servicioSala.ValidarSala(nombreSala);
            return Ok(resultado);
        }
        [HttpGet("dashboard")]
        public async Task<IActionResult> Dashboard()
        {
            var totalPeliculas = await _context.Peliculas.CountAsync();
            var totalSalas = await _context.sala_cines.CountAsync();

            var salasDisponibles = await _context.sala_cines
                .Where(s => s.estado == "activa")
                .CountAsync();

            return Ok(new
            {
                totalPeliculas,
                totalSalas,
                salasDisponibles
            });
        }
        private bool PeliculaExists(int id)
        {
            return _context.Peliculas.Any(e => e.id_pelicula == id);
        }
    }
}
