using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using projeApi.Data;
using projeApi.Models;
using projeApi.Models.DTOs.Home;
using System.Security.Claims;

[Route("api/[controller]")]
[ApiController]
[Authorize] // tüm controller login gerektirir
public class HomeController : ControllerBase
{
    private readonly AppDbContext _context;
    public HomeController(AppDbContext context) => _context = context;

    // admin dashboard sayilari 
    [HttpGet("admin-stats")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<AdminDashboard>> GetAdminStats()
    {
        var dto = new AdminDashboard
        {
            TotalProducts = await _context.Items.CountAsync(),
            CriticalStock = await _context.Stocks.CountAsync(s => s.Quantity < s.MinValue),
            PendingOrders = await _context.OrderHeader.CountAsync(o => o.Status == "Pending"),
            TotalPersonnel = await _context.Users.CountAsync(u => u.Role.RoleName == "Personel")
        };
        return Ok(dto);
    }

    [HttpGet("personnel-stats")]
    [Authorize(Roles = "Personel,Admin")]
    public async Task<ActionResult<PersonelDashboard>> GetPersonnelStats()
    {
        var userId = await GetCurrentUserId();
        if (userId == null) return Forbid();

        var dto = new PersonelDashboard
        {
            ProductCount = await _context.Items.CountAsync(),
            MyOrders = await _context.OrderHeader.CountAsync(o => o.RequestedByUserID == userId),
            MyPendingOrders = await _context.OrderHeader.CountAsync(o => o.RequestedByUserID == userId && o.Status == "Pending"),
            CriticalStock = await _context.Stocks.CountAsync(s => s.Quantity < s.MinValue) 
        };

        return Ok(dto);
    }

    // personel'e özel kendi siparis 
    [HttpGet("my-order-status-summary")]
    [Authorize(Roles = "Personel,Admin")]
    public async Task<IActionResult> GetMyOrderStatusSummary()
    {
        var userId = await GetCurrentUserId();
        if (userId == null) return Forbid();

        var statuses = await _context.OrderHeader
            .Where(o => o.RequestedByUserID == userId)
            .GroupBy(o => o.Status)
            .Select(g => new
            {
                Status = g.Key ?? "Bilinmiyor",
                Count = g.Count()
            })
            .ToListAsync();

        var labels = statuses.Select(s => s.Status).ToList();
        var counts = statuses.Select(s => s.Count).ToList();

        return Ok(new { labels, counts });
    }

    // 🔹 Kategoriye Göre Ürün Sayısı
    [HttpGet("category-summary")]
    [Authorize]
    public async Task<IActionResult> GetCategorySummary()
    {
        var result = await _context.Items
            .GroupBy(i => i.Category)
            .Select(g => new
            {
                Category = g.Key ?? "Bilinmiyor",
                Count = g.Count()
            })
            .ToListAsync();

        var labels = result.Select(r => r.Category).ToList();
        var counts = result.Select(r => r.Count).ToList();

        return Ok(new { labels, counts });
    }

    // 🔹 Stok Özeti (Kritik / Normal)
    [HttpGet("stock-summary")]
    [Authorize]
    public async Task<IActionResult> GetStockSummary()
    {
        var critical = await _context.Stocks.CountAsync(s => s.Quantity < s.MinValue);
        var total = await _context.Stocks.CountAsync();
        var normal = total - critical;

        return Ok(new { critical, normal });
    }

    // siparis durumu (genel)
    [HttpGet("order-status-summary")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetOrderStatusSummary()
    {
        var statuses = await _context.OrderHeader
            .GroupBy(o => o.Status)
            .Select(g => new
            {
                Status = g.Key ?? "Bilinmiyor",
                Count = g.Count()
            })
            .ToListAsync();

        var labels = statuses.Select(s => s.Status).ToList();
        var counts = statuses.Select(s => s.Count).ToList();

        return Ok(new { labels, counts });
    }

    // ortak userId cekme fonksiyonu
    private async Task<int?> GetCurrentUserId()
    {
        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                        ?? User.FindFirst("userId")?.Value;

        if (int.TryParse(userIdStr, out int userId))
            return userId;

        var email = User.FindFirst(ClaimTypes.Email)?.Value
                    ?? User.FindFirst("email")?.Value;

        if (string.IsNullOrWhiteSpace(email))
            return null;

        var foundUserId = await _context.Users
            .Where(u => u.Email == email)
            .Select(u => u.UserID)
            .FirstOrDefaultAsync();

        return foundUserId == 0 ? null : foundUserId;
    }
}
