using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using projeWeb.Models.Stock;
using System.Text;

namespace projeWeb.Controllers
{
    [Authorize]
    public class StockController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public StockController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // arayarak listele
        public async Task<IActionResult> Index(string? itemName, string? category, bool onlyCritical = false)
        {
            ViewBag.ItemName = itemName;
            ViewBag.Category = category;
            ViewBag.OnlyCritical = onlyCritical;

            var client = CreateAuthorizedClient();
            var queryParams = new List<string>();

            if (!string.IsNullOrEmpty(itemName))
                queryParams.Add($"itemName={Uri.EscapeDataString(itemName)}");
            if (!string.IsNullOrEmpty(category))
                queryParams.Add($"category={Uri.EscapeDataString(category)}");
            if (onlyCritical)
                queryParams.Add("onlyCritical=true");

            var url = "https://localhost:7065/api/stock/all";
            if (queryParams.Count > 0)
                url += "?" + string.Join("&", queryParams);

            var response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return RedirectToAction("AccessDenied", "Auth");

            var json = await response.Content.ReadAsStringAsync();
            var stockList = JsonConvert.DeserializeObject<List<StockListViewModel>>(json);

            return View(stockList);
        }


        // ekle
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        // ekle
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Add(StockCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = CreateAuthorizedClient();
            var json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("https://localhost:7065/api/stock/add", content);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            ViewBag.Error = "Ürün eklenemedi.";
            return View(model);
        }

        // guncelle
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Update(int itemId, int stockId)
        {
            var client = CreateAuthorizedClient();
            var response = await client.GetAsync("https://localhost:7065/api/stock/all");
            if (!response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            var json = await response.Content.ReadAsStringAsync();
            var allItems = JsonConvert.DeserializeObject<List<StockListViewModel>>(json);

            var selectedItem = allItems.FirstOrDefault(x => x.ItemID == itemId && x.StockID == stockId);
            if (selectedItem == null)
                return RedirectToAction("Index");

            var model = new StockUpdateViewModel
            {
                ItemID = selectedItem.ItemID,
                StockID = selectedItem.StockID,
                ItemName = selectedItem.ItemName,
                Description = selectedItem.Description,
                Category = selectedItem.Category,
                Quantity = selectedItem.Quantity,
                MinValue = selectedItem.MinValue
            };

            return View(model);
        }

        // guncelle
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Update(StockUpdateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = CreateAuthorizedClient();
            var json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PutAsync("https://localhost:7065/api/stock/update", content);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            ViewBag.Error = "Güncelleme başarısız.";
            return View(model);
        }

        // sil
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int itemId)
        {
            var client = CreateAuthorizedClient();
            var response = await client.DeleteAsync($"https://localhost:7065/api/stock/delete/{itemId}");
            return RedirectToAction("Index");
        }

        // http client 
        private HttpClient CreateAuthorizedClient()
        {
            var token = HttpContext.Session.GetString("JwtToken");
            var client = _httpClientFactory.CreateClient();

            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }

            return client;
        }
    }
}
