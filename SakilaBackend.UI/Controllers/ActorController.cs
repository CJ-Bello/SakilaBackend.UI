using Microsoft.AspNetCore.Mvc;
using SakilaBackend.UI.Models.DTO;

namespace SakilaBackend.UI.Controllers
{
    public class ActorController : Controller
    {
        private readonly HttpClient _client;

        public ActorController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("SakilaAPI");
        }

        public async Task<IActionResult> Index()
        {
            var actors = await _client.GetFromJsonAsync<List<ActorDto>>("actors");
            return View(actors);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(ActorDto actor)
        {
            var response = await _client.PostAsJsonAsync("actors", actor);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");
            return View(actor);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var actor = await _client.GetFromJsonAsync<ActorDto>($"actors/{id}");
            return View(actor);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ActorDto actor)
        {
            var response = await _client.PutAsJsonAsync($"films/{actor.ActorId}", actor);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");
            return View(actor);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var response = await _client.DeleteAsync($"actors/{id}");
            return RedirectToAction("Index");
        }
    }
}
