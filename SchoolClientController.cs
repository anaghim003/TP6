using Microsoft.AspNetCore.Mvc;
using SchoolWebAppClient.Models;
using System.Text;
using System.Text.Json;

namespace SchoolWebAppClient.Controllers
{
    public class SchoolClientController : Controller
    {
        private readonly HttpClient _client;

        
        public SchoolClientController(IHttpClientFactory factory)
        {
            _client = factory.CreateClient("SchoolAPI");
        }

        
        public async Task<IActionResult> GetAllSchools()
        {
            HttpResponseMessage response = await _client
                .GetAsync("api/SchoolsRepo/get-all-schools");

            if (response.IsSuccessStatusCode)
            {
                var schools = await response.Content
                    .ReadFromJsonAsync<IEnumerable<SchoolClient>>();
                return View(schools);
            }
            return View(Enumerable.Empty<SchoolClient>());
        }

    
        public async Task<IActionResult> GetSchoolById(int id)
        {
            HttpResponseMessage response = await _client
                .GetAsync($"api/SchoolsRepo/get-school-by-id/{id}");

            if (response.IsSuccessStatusCode)
            {
                var school = await response.Content
                    .ReadFromJsonAsync<SchoolClient>();
                return View(school);
            }
            return NotFound();
        }

        
        public async Task<IActionResult> GetSchoolByName(string name = "")
        {
            HttpResponseMessage response = await _client
                .GetAsync($"api/SchoolsRepo/search-by-name/{name}");

            if (response.IsSuccessStatusCode)
            {
                var schools = await response.Content
                    .ReadFromJsonAsync<IEnumerable<SchoolClient>>();
                return View(schools);
            }
            return View(Enumerable.Empty<SchoolClient>());
        }

        public IActionResult CreateSchool() => View();

       
        [HttpPost]
        public async Task<IActionResult> CreateSchool(SchoolClient school)
        {
            HttpResponseMessage response = await _client
                .PostAsJsonAsync("api/SchoolsRepo/create-school", school);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(GetAllSchools));

            return View();
        }

        public async Task<IActionResult> EditSchool(int id)
        {
            HttpResponseMessage response = await _client
                .GetAsync($"api/SchoolsRepo/get-school-by-id/{id}");

            if (response.IsSuccessStatusCode)
            {
                var school = await response.Content
                    .ReadFromJsonAsync<SchoolClient>();
                return View(school);
            }
            return NotFound();
        }

    
        [HttpPost]
        public async Task<IActionResult> EditSchool(SchoolClient school)
        {
            HttpResponseMessage response = await _client
                .PutAsJsonAsync($"api/SchoolsRepo/edit-school/{school.Id}", school);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(GetAllSchools));

            return View();
        }

        
        public async Task<IActionResult> DeleteSchool(int id)
        {
            HttpResponseMessage response = await _client
                .GetAsync($"api/SchoolsRepo/get-school-by-id/{id}");

            if (response.IsSuccessStatusCode)
            {
                var school = await response.Content
                    .ReadFromJsonAsync<SchoolClient>();
                return View(school);
            }
            return NotFound();
        }

    
        [HttpPost]
        public async Task<IActionResult> DeleteSchool(SchoolClient school)
        {
            HttpResponseMessage response = await _client
                .DeleteAsync($"api/SchoolsRepo/delete-school/{school.Id}");

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(GetAllSchools));

            return View();
        }
    }
}
