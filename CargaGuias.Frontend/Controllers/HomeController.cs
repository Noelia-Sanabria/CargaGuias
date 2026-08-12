using CargaGuias.Abstractions.DTOs;
using CargaGuias.Frontend.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Net.Http.Json;

namespace CargaGuias.Frontend.Controllers
{
    public class HomeController(HttpClient httpClient) : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> BuscarPorCartaPorte(string numeroCartaPorte)
        {
            var url = $"https://localhost:7169/api/Tramite/carta-porte/{numeroCartaPorte}";

            var response = await httpClient.GetAsync(url);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return NotFound();
            }

            response.EnsureSuccessStatusCode();

            var tramite = await response.Content
                .ReadFromJsonAsync<TramiteDTO>();

            return Ok(tramite);
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
