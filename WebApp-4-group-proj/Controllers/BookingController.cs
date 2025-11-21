using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using WebApp_4_group_proj.Models;

namespace WebApp_4_group_proj.Controllers
{
    public class BookingController : Controller
    {
        private readonly HttpClient _client;

        public BookingController(IHttpClientFactory httpClientFactory)
        {
            // Get the named client you registered
            _client = httpClientFactory.CreateClient("Flight");
        }

        // GET: BookingController
        public async Task<ActionResult> Index()
        {
            string json;
            HttpResponseMessage response;
            response = await _client.GetAsync("api/bookings");

            IEnumerable<Booking> items = Enumerable.Empty<Booking>();

            if (response.IsSuccessStatusCode)
            {
                json = await response.Content.ReadAsStringAsync();

                items = JsonConvert.DeserializeObject<IEnumerable<Booking>>(json);
            }
            return View(items);
        }

        // GET: BookingController/Details/5
        public async Task<ActionResult> Details(int id)
        {
            HttpResponseMessage response;
            Booking item = new Booking();

            response = await _client.GetAsync($"api/bookings/{id}");

            if (response.IsSuccessStatusCode)
            {
                item = await response.Content.ReadAsAsync<Booking>();
            }

            return View(item);
        }

        // GET: BookingController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: BookingController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Booking booking)
        {
            HttpResponseMessage response;

            response = await _client.PostAsJsonAsync("/api/bookings", booking);
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: BookingController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            HttpResponseMessage response;
            Booking item = new Booking();

            response = await _client.GetAsync($"api/bookings/{id}");

            if (response.IsSuccessStatusCode)
            {
                item = await response.Content.ReadAsAsync<Booking>();
            }

            return View(item);
        }

        // POST: BookingController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, Booking booking)
        {
            HttpResponseMessage response;
            string json;
            json = JsonConvert.SerializeObject(booking);

            StringContent content = new StringContent(json, UTF8Encoding.UTF8, "application/json");

            response = await _client.PutAsync($"api/bookings/{id}", content);
            response.EnsureSuccessStatusCode();

            return RedirectToAction(nameof(Index));
        }

        // GET: BookingController/Delete/5
        public async Task<ActionResult> Delete(int id)
        {
            HttpResponseMessage response;
            Booking item = new Booking();

            response = await _client.GetAsync($"api/bookings/{id}");

            if (response.IsSuccessStatusCode)
            {
                item = await response.Content.ReadAsAsync<Booking>();
            }

            return View(item);
        }

        // POST: BookingController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id, Booking booking)
        {
            HttpResponseMessage response;

            response = await _client.DeleteAsync($"api/bookings/{id}");
            response.EnsureSuccessStatusCode();

            return RedirectToAction(nameof(Index));
        }
    }
}
