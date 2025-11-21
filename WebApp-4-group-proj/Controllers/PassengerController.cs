using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using WebApp_4_group_proj.Models;

namespace WebApp_4_group_proj.Controllers
{
    public class PassengerController : Controller
    {
        private readonly HttpClient _client;

        public PassengerController(IHttpClientFactory httpClientFactory)
        {
            // Get the named client you registered
            _client = httpClientFactory.CreateClient("Flight");
        }

        // GET: PassengerController
        public async Task<ActionResult> Index()
        {
            string json;
            HttpResponseMessage response;
            response = await _client.GetAsync("api/passengers");

            IEnumerable<Passenger> items = Enumerable.Empty<Passenger>();

            if (response.IsSuccessStatusCode)
            {
                json = await response.Content.ReadAsStringAsync();

                items = JsonConvert.DeserializeObject<IEnumerable<Passenger>>(json);
            }
            return View(items);
        }

        // GET: PassengerController/Details/5
        public async Task<ActionResult> Details(int id)
        {
            HttpResponseMessage response;
            Passenger item = new Passenger();

            response = await _client.GetAsync($"api/passengers/{id}");

            if (response.IsSuccessStatusCode)
            {
                item = await response.Content.ReadAsAsync<Passenger>();
            }

            return View(item);
        }

        // GET: PassengerController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: PassengerController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Passenger passenger)
        {
            HttpResponseMessage response;

            response = await _client.PostAsJsonAsync("/api/passengers", passenger);
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: PassengerController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            HttpResponseMessage response;
            Passenger item = new Passenger();

            response = await _client.GetAsync($"api/passengers/{id}");

            if (response.IsSuccessStatusCode)
            {
                item = await response.Content.ReadAsAsync<Passenger>();
            }

            return View(item);
        }

        // POST: PassengerController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, Passenger passenger)
        {
            HttpResponseMessage response;
            string json;
            json = JsonConvert.SerializeObject(passenger);

            StringContent content = new StringContent(json, UTF8Encoding.UTF8, "application/json");

            response = await _client.PutAsync($"api/passengers/{id}", content);
            response.EnsureSuccessStatusCode();

            return RedirectToAction(nameof(Index));
        }

        // GET: PassengerController/Delete/5
        public async Task<ActionResult> Delete(int id)
        {
            HttpResponseMessage response;
            Passenger item = new Passenger();

            response = await _client.GetAsync($"api/passengers/{id}");

            if (response.IsSuccessStatusCode)
            {
                item = await response.Content.ReadAsAsync<Passenger>();
            }

            return View(item);
        }

        // POST: PassengerController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id, Passenger passenger)
        {
            HttpResponseMessage response;

            response = await _client.DeleteAsync($"api/passengers/{id}");
            response.EnsureSuccessStatusCode();

            return RedirectToAction(nameof(Index));
        }
    }
}
