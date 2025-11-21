using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using System.Threading.Tasks;
using WebApp_4_group_proj.Models;

namespace WebApp_4_group_proj.Controllers
{
    public class FlightController : Controller
    {
        private readonly HttpClient _client;

        public FlightController(IHttpClientFactory httpClientFactory)
        {
            // Get the named client you registered
            _client = httpClientFactory.CreateClient("Flight");
        }

        // GET: FlightController
        public async Task<ActionResult> Index()
        {
            string json;
            HttpResponseMessage response;
            response = await _client.GetAsync("api/flights");

            IEnumerable<Flight> items = Enumerable.Empty<Flight>();

            if (response.IsSuccessStatusCode)
            {
                json = await response.Content.ReadAsStringAsync();

                items = JsonConvert.DeserializeObject<IEnumerable<Flight>>(json);
            }
            return View(items);
        }

        // GET: FlightController/Details/5
        public async Task<ActionResult> Details(int id)
        {
            HttpResponseMessage response;
            Flight item = new Flight();

            response = await _client.GetAsync($"api/flights/{id}");

            if (response.IsSuccessStatusCode)
            {
                item = await response.Content.ReadAsAsync<Flight>();
            }

            return View(item);
        }

        // GET: FlightController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: FlightController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Flight flight)
        {
            HttpResponseMessage response;

            response = await _client.PostAsJsonAsync("/api/flights", flight);
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: FlightController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            HttpResponseMessage response;
            Flight item = new Flight();

            response = await _client.GetAsync($"api/flights/{id}");

            if (response.IsSuccessStatusCode)
            {
                item = await response.Content.ReadAsAsync<Flight>();
            }

            return View(item);
        }

        // POST: FlightController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, Flight flight)
        {
            HttpResponseMessage response;
            string json;
            json = JsonConvert.SerializeObject(flight);

            StringContent content = new StringContent(json, UTF8Encoding.UTF8, "application/json");

            response = await _client.PutAsync($"api/flights/{id}", content);
            response.EnsureSuccessStatusCode();

            return RedirectToAction(nameof(Index));
        }

        // GET: FlightController/Delete/5
        public async Task<ActionResult> Delete(int id)
        {
            HttpResponseMessage response;
            Flight item = new Flight();

            response = await _client.GetAsync($"api/flights/{id}");

            if (response.IsSuccessStatusCode)
            {
                item = await response.Content.ReadAsAsync<Flight>();
            }

            return View(item);
        }

        // POST: FlightController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id, IFormCollection collection)
        {
            HttpResponseMessage response;

            response = await _client.DeleteAsync($"api/flights/{id}");
            response.EnsureSuccessStatusCode();

            return RedirectToAction(nameof(Index));
        }
    }
}
