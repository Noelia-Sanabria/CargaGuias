using CargaGuias.Abstractions.DTOs;
using CargaGuias.Frontend.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace CargaGuias.Frontend.Controllers
{
    public class HomeController(HttpClient httpClient) : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ProcesarCartaPorte(IFormFile archivoCartaPorte)
        {
            if (archivoCartaPorte == null || archivoCartaPorte.Length == 0)
            {
                return BadRequest("Debe seleccionar un archivo PDF.");
            }

            if (!archivoCartaPorte.ContentType.Equals(
                    "application/pdf",
                    StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("El archivo seleccionado debe ser un PDF.");
            }

            using var contenido = new MultipartFormDataContent();

            using var stream = archivoCartaPorte.OpenReadStream();
            using var archivo = new StreamContent(stream);

            archivo.Headers.ContentType =
                new MediaTypeHeaderValue("application/pdf");

            contenido.Add(
                archivo,
                "archivoCartaPorte",
                archivoCartaPorte.FileName);

            var response = await httpClient.PostAsync(
                "https://localhost:7169/api/Tramite/procesar-carta-porte",
                contenido);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                return Content(error, "text/plain");
            }

            var resultado = await response.Content
       .ReadFromJsonAsync<CartaPorteExtraidaDTO>();

            return Ok(resultado);
        }

        [HttpGet]
        public async Task<IActionResult> BuscarPorCartaPorte(
            string numeroCartaPorte)
        {
            var url =
                $"https://localhost:7169/api/Tramite/carta-porte/{numeroCartaPorte}";

            var response = await httpClient.GetAsync(url);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }

            response.EnsureSuccessStatusCode();

            var tramite = await response.Content
                .ReadFromJsonAsync<TramiteDTO>();

            return Ok(tramite);
        }

        [HttpGet]
        public async Task<IActionResult> BuscarPorAnioFiscal(int anioFiscal)
        {
            var url =
                $"https://localhost:7169/api/Tramite/anio-fiscal/{anioFiscal}";

            var response = await httpClient.GetAsync(url);

            response.EnsureSuccessStatusCode();

            var tramites = await response.Content
                .ReadFromJsonAsync<List<TramiteDTO>>();

            return Ok(tramites);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(
                new ErrorViewModel
                {
                    RequestId =
                        Activity.Current?.Id
                        ?? HttpContext.TraceIdentifier
                });
        }
    }
}