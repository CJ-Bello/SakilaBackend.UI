using Microsoft.AspNetCore.Mvc;
using SakilaBackend.UI.Models.DTO;

namespace SakilaBackend.UI.Controllers
{
    public class FilmActorController : Controller
    {
        private readonly HttpClient _client;

        public FilmActorController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("SakilaAPI");
        }

        public async Task<IActionResult> Index()
        {
            var filmactors = await _client.GetFromJsonAsync<List<FilmActorDto>>("filmactors");
            return View(filmactors);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(FilmActorDto filmactor)
        {
            var response = await _client.PostAsJsonAsync("filmactors", filmactor);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");
            return View(filmactor);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var filmactor = await _client.GetFromJsonAsync<FilmActorDto>($"filmactors/{id}");
            return View(filmactor);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(FilmActorDto filmactor)
        {
            var response = await _client.PutAsJsonAsync($"filmactors/{filmactor.FilmId}", filmactor);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");
            return View(filmactor);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var response = await _client.DeleteAsync($"filmactors/{id}");
            return RedirectToAction("Index");
        }
    }
}
