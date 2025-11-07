using Microsoft.AspNetCore.Mvc;
using SakilaBackend.UI.Models.DTO;

namespace SakilaBackend.UI.Controllers
{
    public class FilmCategoryController : Controller
    {
        private readonly HttpClient _client;

        public FilmCategoryController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("SakilaAPI");
        }

        public async Task<IActionResult> Index()
        {
            var filmcategories = await _client.GetFromJsonAsync<List<FilmCategoryDto>>("filmcategories");
            return View(filmcategories);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(FilmCategoryDto filmcategory)
        {
            var response = await _client.PostAsJsonAsync("filmcategories", filmcategory);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");
            return View(filmcategory);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var filmcategory = await _client.GetFromJsonAsync<FilmCategoryDto>($"filmcategories/{id}");
            return View(filmcategory);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(FilmCategoryDto filmcategory)
        {
            var response = await _client.PutAsJsonAsync($"films/{filmcategory.FilmId}", filmcategory);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");
            return View(filmcategory);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var response = await _client.DeleteAsync($"filmcategories/{id}");
            return RedirectToAction("Index");
        }
    }
}
