using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using projeWeb.Models.Order;
using System.Net.Http.Headers;
using System.Text;

[Authorize]
public class OrderController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public OrderController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    private HttpClient CreateAuthorizedClient()
    {
        var token = HttpContext.Session.GetString("JwtToken");
        var client = _httpClientFactory.CreateClient();
        if (!string.IsNullOrEmpty(token))
        {
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }
        return client;
    }

    // Varsayılan: Personelin kendi sipariş listesi
    public async Task<IActionResult> Index() => await MyOrders("All");

    // Personelin kendi siparişleri (duruma göre filtreli)
    public async Task<IActionResult> MyOrders(string? status)
    {
        var client = CreateAuthorizedClient();

        var endpoint = "https://localhost:7065/api/Order/my";
        if (!string.IsNullOrEmpty(status) && status != "All")
            endpoint += $"?status={status}";

        var resp = await client.GetAsync(endpoint);
        if (!resp.IsSuccessStatusCode)
            return View("Index", new List<OrderListViewModel>());

        var json = await resp.Content.ReadAsStringAsync();
        var orders = JsonConvert.DeserializeObject<List<OrderListViewModel>>(json) ?? new();

        ViewBag.CurrentStatus = status ?? "All";
        return View("Index", orders);
    }

    // Admin tüm siparişleri görebilir (duruma göre filtreli)
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AllOrders(string? status)
    {
        var client = CreateAuthorizedClient();

        var endpoint = "https://localhost:7065/api/Order/all";
        if (!string.IsNullOrEmpty(status) && status != "All")
            endpoint += $"?status={status}";

        var resp = await client.GetAsync(endpoint);
        if (!resp.IsSuccessStatusCode)
            return View("Index", new List<OrderListViewModel>());

        var json = await resp.Content.ReadAsStringAsync();
        var orders = JsonConvert.DeserializeObject<List<OrderListViewModel>>(json) ?? new();

        ViewBag.CurrentStatus = status ?? "All";
        return View("Index", orders);
    }

    // Sipariş oluşturma sayfası (ürün üzerinden)
    [HttpGet]
    public async Task<IActionResult> Create(int itemId)
    {
        var client = CreateAuthorizedClient();
        var resp = await client.GetAsync($"https://localhost:7065/api/Stock/{itemId}");
        if (!resp.IsSuccessStatusCode)
        {
            TempData["ErrorMessage"] = "Ürün bilgileri alınamadı.";
            return RedirectToAction("Index");
        }

        var json = await resp.Content.ReadAsStringAsync();
        var item = JsonConvert.DeserializeObject<projeWeb.Models.Stock.StockListViewModel>(json);
        if (item == null)
        {
            TempData["ErrorMessage"] = "Ürün bulunamadı.";
            return RedirectToAction("Index");
        }

        var vm = new OrderCreateViewModel
        {
            ItemID = item.ItemID,
            ItemName = item.ItemName,
            AvailableStock = item.Quantity
        };
        return View(vm);
    }

    // Sipariş gönderme (POST) – başarılıysa aynı sayfada başarı mesajı
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OrderCreateViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var client = CreateAuthorizedClient();
        var json = JsonConvert.SerializeObject(model);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var resp = await client.PostAsync("https://localhost:7065/api/Order/create", content);
        if (resp.IsSuccessStatusCode)
        {
            TempData["SuccessMessage"] = "Sipariş başarıyla oluşturuldu.";
            // Aynı ekrana geri dön, mesajı göster
            return RedirectToAction("Create", new { itemId = model.ItemID });
        }

        ViewBag.Error = "Sipariş oluşturulamadı.";
        return View(model);
    }

    // Sipariş detay
    public async Task<IActionResult> Details(int id)
    {
        var client = CreateAuthorizedClient();
        var resp = await client.GetAsync($"https://localhost:7065/api/Order/{id}");
        if (!resp.IsSuccessStatusCode)
        {
            TempData["ErrorMessage"] = "Sipariş detayı alınamadı.";
            return RedirectToAction("Index");
        }

        var json = await resp.Content.ReadAsStringAsync();
        var detail = JsonConvert.DeserializeObject<OrderDetailViewModel>(json);
        if (detail == null)
        {
            TempData["ErrorMessage"] = "Sipariş bulunamadı.";
            return RedirectToAction("Index");
        }

        return View("Details", detail);
    }

    // Admin: Onay
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var client = CreateAuthorizedClient();
        var resp = await client.PostAsync($"https://localhost:7065/api/Order/{id}/approve", null);
        TempData[resp.IsSuccessStatusCode ? "SuccessMessage" : "ErrorMessage"] =
            resp.IsSuccessStatusCode ? "Sipariş onaylandı." : "Onay işlemi başarısız.";
        return RedirectToAction("AllOrders");
    }

    // Admin: Reddet
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id)
    {
        var client = CreateAuthorizedClient();
        var resp = await client.PostAsync($"https://localhost:7065/api/Order/{id}/reject", null);
        TempData[resp.IsSuccessStatusCode ? "SuccessMessage" : "ErrorMessage"] =
            resp.IsSuccessStatusCode ? "Sipariş reddedildi." : "Reddetme işlemi başarısız.";
        return RedirectToAction("AllOrders");
    }
}
