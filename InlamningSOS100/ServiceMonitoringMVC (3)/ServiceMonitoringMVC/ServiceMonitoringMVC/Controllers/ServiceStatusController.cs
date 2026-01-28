using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ServiceMonitoringMVC.Models;
using System.Net.Http.Headers;
using System.Text;

namespace ServiceMonitoringMVC.Controllers
{
    public class ServiceStatusController : Controller
    {
        private readonly HttpClient _httpClient;
        private static readonly string GetServicesUrl = "https://localhost:7285/services"; 
        private static readonly string CreateServiceUrl = "https://localhost:7285/service"; 
        private static string DeleteServiceUrl(int id) => $"https://localhost:7285/service/{id}"; 

        public ServiceStatusController(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        // Hämta alla tjänster 
        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync(GetServicesUrl);

            var jsonString = await response.Content.ReadAsStringAsync();
            var services = JsonConvert.DeserializeObject<List<Service>>(jsonString);

            return View(services);
        }

        // Visa formulär för att lägga till tjänst
        public IActionResult Create()
        {
            return View();
        }

        //Lägga till en tjänst
       [HttpPost]
        public async Task<IActionResult> Create(Service service)
        {
            var jsonContent = new StringContent(JsonConvert.SerializeObject(service), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(CreateServiceUrl, jsonContent);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            return View(service);
        }

        //Ta bort en tjänst
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _httpClient.DeleteAsync(DeleteServiceUrl(id));

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            return View();
        }
    }
}
