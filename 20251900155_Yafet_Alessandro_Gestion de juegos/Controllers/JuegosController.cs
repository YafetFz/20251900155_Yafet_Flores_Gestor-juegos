using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using _20251900155_Yafet_Alessandro_Gestion_de_juegos.Models;
using _20251900155_Yafet_Alessandro_Gestion_de_juegos.Freature;

namespace _20251900155_Yafet_Alessandro_Gestion_de_juegos.Controllers
{
    [Route("api/JuegosController")]
    [ApiController]
    public class JuegosController : ControllerBase
    {
        private readonly JuegoAppService juegoAppService;

        public JuegosController(JuegoAppService juegoAppService)
        {
            this.juegoAppService = juegoAppService;
        }

        // Listar todos los juegos
        [HttpGet("ListarJuegos")]
        public IActionResult ObtenerJuegos()
        {
            List<Juego> juegos = juegoAppService.ObtenerJuegos();
            return Ok(juegos);
        }

        // Obtener juego por Id
        [HttpGet]
        [Route("ObtenerJuegoPorId/{id}")]
        public IActionResult ObtenerJuegoPorId([FromRoute] int id)
        {
            return Ok(juegoAppService.ObtenerJuegoId(id));
        }

        // Agregar nuevo juego
        [HttpPost]
        [Route("AgregarJuego")]
        public IActionResult GuardarJuego([FromBody] Juego juego)
        {
            if (!juegoAppService.GuardarJuegoConValidacion(juego))
            {
                return BadRequest("El juego no cumple las validaciones de negocio");
            }

            return Ok("Juego agregado exitosamente");
        }

        // Actualizar juego
        [HttpPut]
        [Route("ActualizarJuego")]
        public IActionResult ActualizarJuego([FromBody] Juego juego)
        {
            juegoAppService.ActualizarJuego(juego);
            return Ok("Juego actualizado exitosamente");
        }

        //  Eliminar juego
        [HttpDelete]
        [Route("EliminarJuego/{id}")]
        public IActionResult EliminarJuego([FromRoute] int id)
        {
            juegoAppService.EliminarJuego(id);
            return Ok("Juego eliminado exitosamente");
        }
    }
}
