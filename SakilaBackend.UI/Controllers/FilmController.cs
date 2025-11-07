using Microsoft.AspNetCore.Mvc;
using SakilaBackend.UI.Models.DTO;

namespace SakilaBackend.UI.Controllers
{
    public class FilmController : Controller
    {
        private readonly HttpClient _client;

        public FilmController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("SakilaAPI");
        }

        public async Task<IActionResult> Index()
        {
            var films = await _client.GetFromJsonAsync<List<FilmDto>>("films");
            return View(films);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(FilmDto film)
        {
            var response = await _client.PostAsJsonAsync("films", film);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");
            return View(film);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var film = await _client.GetFromJsonAsync<FilmDto>($"films/{id}");
            return View(film);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(FilmDto film)
        {
            var response = await _client.PutAsJsonAsync($"films/{film.FilmId}", film);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");
            return View(film);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var response = await _client.DeleteAsync($"films/{id}");
            return RedirectToAction("Index");
        }
    }
}
