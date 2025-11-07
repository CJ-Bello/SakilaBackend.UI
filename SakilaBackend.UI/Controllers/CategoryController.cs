using Microsoft.AspNetCore.Mvc;
using SakilaBackend.UI.Models.DTO;

namespace SakilaBackend.UI.Controllers
{
    public class CategoryController : Controller
    {
        private readonly HttpClient _client;

        public CategoryController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("SakilaAPI");
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _client.GetFromJsonAsync<List<CategoryDto>>("categories");
            return View(categories);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(CategoryDto category)
        {
            var response = await _client.PostAsJsonAsync("categories", category);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");
            return View(category);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var category = await _client.GetFromJsonAsync<CategoryDto>($"categories/{id}");
            return View(category);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(CategoryDto category)
        {
            var response = await _client.PutAsJsonAsync($"categories/{category.CategoryId}", category);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");
            return View(category);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var response = await _client.DeleteAsync($"categories/{id}");
            return RedirectToAction("Index");
        }
    }
}
