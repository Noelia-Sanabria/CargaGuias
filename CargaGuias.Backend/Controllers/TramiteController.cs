using CargaGuias.Abstractions.DTOs;
using CargaGuias.Abstractions.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CargaGuias.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TramiteController(
        ITramiteRepository tramiteRepository,
        ICartaPorteExtractor cartaPorteExtractor) : ControllerBase
    {
        [HttpGet("carta-porte/{numeroCartaPorte}")]
        public async Task<ActionResult<TramiteDTO>> ObtenerPorCartaPorte(
            string numeroCartaPorte)
        {
            var tramite = await tramiteRepository
                .ObtenerPorCartaPorteAsync(numeroCartaPorte);

            if (tramite is null)
            {
                return NotFound();
            }

            return Ok(tramite);
        }

        [HttpGet("anio-fiscal/{anioFiscal:int}")]
        public async Task<ActionResult<List<TramiteDTO>>> ObtenerPorAnioFiscal(
            int anioFiscal)
        {
            var tramites = await tramiteRepository
                .ObtenerPorAnioFiscalAsync(anioFiscal);

            return Ok(tramites);
        }

        [HttpPost("procesar-carta-porte")]
        public async Task<ActionResult<CartaPorteExtraidaDTO>> ProcesarCartaPorte(
            IFormFile archivoCartaPorte)
        {
            if (archivoCartaPorte == null || archivoCartaPorte.Length == 0)
            {
                return BadRequest("Debe enviar un archivo PDF.");
            }

            if (!archivoCartaPorte.ContentType.Equals(
                    "application/pdf",
                    StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("El archivo debe ser un PDF.");
            }

            using var stream = archivoCartaPorte.OpenReadStream();

            var resultado = await cartaPorteExtractor.ExtraerAsync(stream);

            return Ok(resultado);
        }
    }
}