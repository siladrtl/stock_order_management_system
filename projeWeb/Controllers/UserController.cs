using projeWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using projeWeb.Models.User;
using System.Text;

[Authorize(Roles = "Admin")]
public class UserController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public UserController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    private void AddJwtToken(HttpClient client)
    {
        var token = HttpContext.Session.GetString("JwtToken");
        if (!string.IsNullOrEmpty(token))
        {
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }
    }

    // personel listeleme
    public async Task<IActionResult> Index(string? search)
    {
        var client = _httpClientFactory.CreateClient();
        AddJwtToken(client);

        var url = "https://localhost:7065/api/User";
        if (!string.IsNullOrWhiteSpace(search))
            url += $"?search={Uri.EscapeDataString(search)}";

        var res = await client.GetAsync(url);
        if (!res.IsSuccessStatusCode)
        {
            TempData["Error"] = "Personel listesi alınamadı.";
            return View(new List<UserListItemViewModel>());
        }

        var json = await res.Content.ReadAsStringAsync();
        var list = JsonConvert.DeserializeObject<List<UserListItemViewModel>>(json) ?? new();
        ViewBag.Search = search;
        return View(list);
    }

    // 
    [HttpGet]
    public IActionResult Create() => View(new UserCreateViewModel());

 // personel eklerken kullan 
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserCreateViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var client = _httpClientFactory.CreateClient();
        AddJwtToken(client);

        var payload = JsonConvert.SerializeObject(new
        {
            firstName = model.FirstName,
            lastName = model.LastName,
            email = model.Email,
            password = model.Password
        });
        var content = new StringContent(payload, Encoding.UTF8, "application/json");

        var res = await client.PostAsync("https://localhost:7065/api/User", content);
        if (!res.IsSuccessStatusCode)
        {
            ViewBag.StatusCode = res.StatusCode;
            ViewBag.ApiError = await res.Content.ReadAsStringAsync();
            ViewBag.Error = "Ekleme başarısız.";
            return View(model);
        }

        TempData["Success"] = "Personel eklendi.";
        return RedirectToAction(nameof(Index));
    }

    // personel guncelle

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var client = _httpClientFactory.CreateClient();
        AddJwtToken(client);

        var res = await client.GetAsync($"https://localhost:7065/api/User/{id}");
        if (!res.IsSuccessStatusCode)
        {
            TempData["Error"] = "Personel bilgileri alınamadı.";
            return RedirectToAction(nameof(Index));
        }

        var json = await res.Content.ReadAsStringAsync();
        var dto = JsonConvert.DeserializeObject<UserEditViewModel>(json);
        if (dto == null)
        {
            TempData["Error"] = "Kayıt bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        dto.Password = null; // formda boş gelsin
        return View(dto);
    }

    // 
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UserEditViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var client = _httpClientFactory.CreateClient();
        AddJwtToken(client);

        object payload = string.IsNullOrWhiteSpace(model.Password)
            ? new { firstName = model.FirstName, lastName = model.LastName, email = model.Email }
            : new { firstName = model.FirstName, lastName = model.LastName, email = model.Email, password = model.Password };

        var json = JsonConvert.SerializeObject(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var res = await client.PutAsync($"https://localhost:7065/api/User/{model.UserID}", content);
        if (!res.IsSuccessStatusCode)
        {
            ViewBag.Error = "Güncelleme başarısız.";
            return View(model);
        }

        TempData["Success"] = "Güncelleme başarılı.";
        return RedirectToAction(nameof(Index));
    }

    // DELETE (onay linki)
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var client = _httpClientFactory.CreateClient();
        AddJwtToken(client);

        var res = await client.DeleteAsync($"https://localhost:7065/api/User/{id}");
        TempData[res.IsSuccessStatusCode ? "Success" : "Error"] =
            res.IsSuccessStatusCode ? "Silme işlemi başarılı." : "Silme işlemi başarısız.";

        return RedirectToAction(nameof(Index));
    }
}
