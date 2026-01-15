using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using projeWeb.Models.Home;
using System.Net.Http.Headers;

[Authorize]
public class HomeController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public HomeController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    private HttpClient CreateAuthorizedClient()
    {
        var token = HttpContext.Session.GetString("JwtToken");
        var client = _httpClientFactory.CreateClient();
        if (!string.IsNullOrEmpty(token))
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        client.BaseAddress = new Uri("https://localhost:7065");
        return client;
    }

    public async Task<IActionResult> Index()
    {
        var role = HttpContext.Session.GetString("Role");
        var fullName = HttpContext.Session.GetString("FullName");

        var model = new HomeDashboardViewModel
        {
            Role = role ?? "",
            FullName = fullName
        };

        if (string.IsNullOrEmpty(role))
            return View(model);

        var client = CreateAuthorizedClient();

        // Admin için istatistik çek
        if (role == "Admin")
        {
            var response = await client.GetAsync("api/home/admin-stats");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var vm = JsonConvert.DeserializeObject<AdminViewModel>(json);

                if (vm != null)
                {
                    model.TotalProducts = vm.TotalProducts;
                    model.CriticalStock = vm.CriticalStock;
                    model.PendingOrders = vm.PendingOrders;
                    model.TotalPersonnel = vm.TotalPersonnel;
                }
            }
        }
        // Personel için istatistik çek
        else if (role == "Personel")
        {
            var response = await client.GetAsync("api/home/personnel-stats");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var vm = JsonConvert.DeserializeObject<PersonnelViewModel>(json);

                if (vm != null)
                {
                    model.ProductCount = vm.ProductCount;
                    model.MyOrders = vm.MyOrders;
                    model.MyPendingOrders = vm.MyPendingOrders;
                    model.CriticalStock = vm.CriticalStock; // 🔥 EKLENDİ: kritik ürün adedi
                }
            }
        }

        // Kritik stokları getir (gerekirse tabloda kullanılır)
        var critResp = await client.GetAsync("api/items/critical");
        if (critResp.IsSuccessStatusCode)
        {
            var json = await critResp.Content.ReadAsStringAsync();
            var list = JsonConvert.DeserializeObject<List<CriticalItemVm>>(json);
            if (list != null) model.CriticalItems = list;
        }

        // Aylık siparişler (çizgi grafik için)
        var chartResp = await client.GetAsync("api/home/monthly-orders?months=6");
        if (chartResp.IsSuccessStatusCode)
        {
            var json = await chartResp.Content.ReadAsStringAsync();
            dynamic chartData = JsonConvert.DeserializeObject(json)!;
            model.MonthLabels = ((IEnumerable<object>)chartData.labels).Select(x => x.ToString()!).ToList();
            model.OrdersPerMonth = ((IEnumerable<object>)chartData.values).Select(x => Convert.ToInt32(x)).ToList();
        }

        // Son 5 işlem (loglar)
        var logResp = await client.GetAsync("api/logs/recent?take=5");
        if (logResp.IsSuccessStatusCode)
        {
            var json = await logResp.Content.ReadAsStringAsync();
            var acts = JsonConvert.DeserializeObject<List<ActivityVm>>(json);
            if (acts != null) model.RecentActivities = acts.OrderByDescending(a => a.Date).ToList();
        }

        // Ürün kategorisi özeti (bar chart)
        var catResponse = await client.GetAsync("api/home/category-summary");
        if (catResponse.IsSuccessStatusCode)
        {
            var json = await catResponse.Content.ReadAsStringAsync();
            dynamic result = JsonConvert.DeserializeObject(json)!;
            model.CategoryLabels = ((IEnumerable<object>)result.labels).Select(x => x.ToString()!).ToList();
            model.CategoryCounts = ((IEnumerable<object>)result.counts).Select(x => Convert.ToInt32(x)).ToList();
        }

        // Stok durumu (kritik / normal doughnut chart)
        var stockResponse = await client.GetAsync("api/home/stock-summary");
        if (stockResponse.IsSuccessStatusCode)
        {
            var json = await stockResponse.Content.ReadAsStringAsync();
            dynamic result = JsonConvert.DeserializeObject(json)!;
            model.CriticalCount = (int)result.critical;
            model.NormalCount = (int)result.normal;
        }

        // Sipariş durumu (doughnut chart)
        HttpResponseMessage orderStatusResponse;
        if (role == "Admin")
            orderStatusResponse = await client.GetAsync("api/home/order-status-summary");
        else
            orderStatusResponse = await client.GetAsync("api/home/my-order-status-summary");

        if (orderStatusResponse.IsSuccessStatusCode)
        {
            var json = await orderStatusResponse.Content.ReadAsStringAsync();
            dynamic result = JsonConvert.DeserializeObject(json)!;
            model.OrderStatusLabels = ((IEnumerable<object>)result.labels).Select(x => x.ToString()!).ToList();
            model.OrderStatusCounts = ((IEnumerable<object>)result.counts).Select(x => Convert.ToInt32(x)).ToList();
        }

        return View(model);
    }
}
