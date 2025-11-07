using Microsoft.AspNetCore.Mvc;
using SakilaBackend.UI.Models.DTO;

namespace SakilaBackend.UI.Controllers
{
    public class StaffController : Controller
    {
        private readonly HttpClient _client;

        public StaffController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("SakilaAPI");
        }

        public async Task<IActionResult> Index()
        {
            var staffs = await _client.GetFromJsonAsync<List<StaffDto>>("staffs");
            return View(staffs);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(StaffDto staff)
        {
            var response = await _client.PostAsJsonAsync("staffs", staff);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");
            return View(staff);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var staff = await _client.GetFromJsonAsync<StaffDto>($"staffs/{id}");
            return View(staff);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(StaffDto staff)
        {
            var response = await _client.PutAsJsonAsync($"films/{staff.StaffId}", staff);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");
            return View(staff);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var response = await _client.DeleteAsync($"staffs/{id}");
            return RedirectToAction("Index");
        }
    }
}
