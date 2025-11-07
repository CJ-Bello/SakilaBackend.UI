using Microsoft.AspNetCore.Mvc;
using SakilaBackend.UI.Models.DTO;

namespace SakilaBackend.UI.Controllers
{
    public class CustomerController : Controller
    {
        private readonly HttpClient _client;

        public CustomerController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("SakilaAPI");
        }

        public async Task<IActionResult> Index()
        {
            var customers = await _client.GetFromJsonAsync<List<CustomerDto>>("customers");
            return View(customers);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(CustomerDto customer)
        {
            var response = await _client.PostAsJsonAsync("customers", customer);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");
            return View(customer);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var customer = await _client.GetFromJsonAsync<CustomerDto>($"customers/{id}");
            return View(customer);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(CustomerDto customer)
        {
            var response = await _client.PutAsJsonAsync($"films/{customer.CustomerId}", customer);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");
            return View(customer);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var response = await _client.DeleteAsync($"customers/{id}");
            return RedirectToAction("Index");
        }
    }
}
