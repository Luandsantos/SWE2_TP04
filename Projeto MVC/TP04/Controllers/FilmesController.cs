using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using TP04.Models;

namespace TP04.Controllers
{
    public class FilmesController : Controller
    {
        private readonly string apiUrl = "https://localhost:7183/api/Filmes";

        public async Task<IActionResult> Index()
        {
            List<Filme> listaFilmes = new List<Filme>();

            using var httpClient = new HttpClient();
            var response = await httpClient.GetAsync(apiUrl);
            if (response.IsSuccessStatusCode)
            {
                var apiResponse = await response.Content.ReadAsStringAsync();
                listaFilmes = JsonSerializer.Deserialize<List<Filme>>(apiResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }

            return View("~/Views/Filmes/Index.cshtml", listaFilmes);
        }

        public ViewResult GetFilme() => View();
        [HttpPost]
        public async Task<IActionResult> GetFilme(int id)
        {
            Filme filme = new Filme();

            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync(apiUrl + "/" + id))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    filme = JsonSerializer.Deserialize<Filme>(apiResponse, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
            }
            return View(filme);
        }

        public ViewResult AddFilme() => View();

        [HttpPost]
        public async Task<IActionResult> AddFilme(Filme filme)
        {
            Filme filmeRecebido = new Filme();

            using (var httpClient = new HttpClient())
            {
                var json = JsonSerializer.Serialize(filme);

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                using (var response = await httpClient.PostAsync(apiUrl, content))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    filmeRecebido = JsonSerializer.Deserialize<Filme>(apiResponse, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
            }

            return View(filmeRecebido);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateFilme(int id)
        {
            Filme filme = new Filme();
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync(apiUrl + "/" + id))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    filme = JsonSerializer.Deserialize<Filme>(apiResponse, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
            }
            return View(filme);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateFilme(Filme filme)
        {
            using (var httpClient = new HttpClient())
            {
                var json = JsonSerializer.Serialize(filme);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await httpClient.PutAsync(apiUrl + "/" + filme.FilmeId, content);

                if (!response.IsSuccessStatusCode)
                    ViewBag.Result = "Erro";
                else
                    ViewBag.Result = "Sucesso";
            }

            return View(filme);
        }



        [HttpPost]
        public async Task<IActionResult> DeleteFilme(int FilmeId)
        {
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.DeleteAsync(apiUrl + "/" + FilmeId))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                }
            }
            return RedirectToAction("Index");
        }
    }
}
