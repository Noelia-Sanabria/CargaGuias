using CargaGuias.Abstractions.DTOs;
using CargaGuias.Abstractions.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CargaGuias.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TramiteController(ITramiteRepository tramiteRepository) : ControllerBase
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
    }
}