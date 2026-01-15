using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using projeApi.Data;
using projeApi.Models;
using projeApi.Models.DTOs.Orders;
using System.Security.Claims;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class OrderController : ControllerBase
{
    private readonly AppDbContext _context;

    public OrderController(AppDbContext context)
    {
        _context = context;
    }

    private string GetCurrentUserEmail()
    {
        return User.FindFirstValue(ClaimTypes.Email) ?? "unknown@system.local";
    }

    // siparis olustur 
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] OrderCreate model)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var email = GetCurrentUserEmail();

        var header = new OrderHeader
        {
            DocumentNo = $"DOC-{DateTime.Now:yyyyMMddHHmmss}",
            RequestedByUserID = userId,
            CreatedBy = email,
            CreatedDate = DateTime.Now,
            Status = "Pending"
        };

        var detail  = new OrderDetail
        {
            ItemID = model.ItemID,
            Quantity = model.Quantity
        };

        header.OrderDetails = new List<OrderDetail> { detail };

        _context.OrderHeader.Add(header);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Sipariş başarıyla oluşturuldu." });
    }

    // personelin kendi siparisleri
    [HttpGet("my")]
    public async Task<IActionResult> MyOrders([FromQuery] string? status)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        var query = _context.OrderHeader
            .Include(o => o.RequestedBy)
            .Include(o => o.OrderDetails)
            .Where(o => o.RequestedByUserID == userId);

        // status filtrelemesi
        if (!string.IsNullOrEmpty(status) && status != "All")
        {
            query = query.Where(o => o.Status == status);
        }

        var orders = await query
            .OrderByDescending(o => o.CreatedDate)
            .Select(o => new OrderList
            {
                OrderID = o.OrderID,
                DocumentNo = o.DocumentNo,
                RequestedByEmail = o.RequestedBy!.Email!,
                Status = o.Status,
                CreatedDate = o.CreatedDate,
                LineCount = o.OrderDetails!.Count,
                TotalQuantity = o.OrderDetails!.Sum(d => d.Quantity)
            })
            .ToListAsync();

        return Ok(orders);
    }

    // tum siparisler (admin)
    [HttpGet("all")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AllOrders([FromQuery] string? status)
    {
        var query = _context.OrderHeader
            .Include(o => o.RequestedBy)
            .Include(o => o.OrderDetails)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status) && status != "All")
        {
            query = query.Where(o => o.Status == status);
        }

        var orders = await query
            .OrderByDescending(o => o.CreatedDate)
            .Select(o => new OrderList
            {
                OrderID = o.OrderID,
                DocumentNo = o.DocumentNo,
                RequestedByEmail = o.RequestedBy!.Email!,
                Status = o.Status,
                CreatedDate = o.CreatedDate,
                LineCount = o.OrderDetails!.Count,
                TotalQuantity = o.OrderDetails!.Sum(d => d.Quantity)
            })
         .ToListAsync();

        return Ok(orders);
    }

    // detay goruntule
    [HttpGet("{orderId}")]
    public async Task<IActionResult> GetDetail(int orderId)
    {
        var order = await _context.OrderHeader
            .Include(o => o.RequestedBy)
            .Include(o => o.OrderDetails).ThenInclude(d => d.Item)
            .FirstOrDefaultAsync(o => o.OrderID == orderId);

        if (order == null)
            return NotFound();

        var dto = new OrderDetailDTO
        {
            OrderID = order.OrderID,
            DocumentNo = order.DocumentNo,
            RequestedByEmail = order.RequestedBy?.Email ?? "",
            Status = order.Status,
            CreatedDate = order.CreatedDate,
            ModifiedByEmail = order.ModifiedBy ?? "",
            ModifiedDate = order.ModifiedDate,
            Lines = order.OrderDetails!.Select(d => new OrderDetailDTO.Line
            {
                OrderDetailID = d.OrderDetailID,
                ItemID = d.ItemID,
                ItemName = d.Item!.ItemName,
                Quantity = d.Quantity
            }).ToList()
        };

        return Ok(dto);
    }

    // siparisi onayla (admin)
    [HttpPost("{id}/approve")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ApproveOrder(int id)
    {
        var order = await _context.OrderHeader.FindAsync(id);
        if (order == null)
            return NotFound();

        order.Status = "Approved";
        order.ModifiedDate = DateTime.Now;
        order.ModifiedBy = User.FindFirst(ClaimTypes.Email)?.Value ?? "unknown";

        await _context.SaveChangesAsync();
        return Ok();
    }

    // siparisi reddet (admin)
    [HttpPost("{id}/reject")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> RejectOrder(int id)
    {
        var order = await _context.OrderHeader.FindAsync(id);
        if (order == null)
            return NotFound();

        order.Status = "Rejected";
        order.ModifiedDate = DateTime.Now;
        order.ModifiedBy = User.FindFirst(ClaimTypes.Email)?.Value ?? "unknown";

        await _context.SaveChangesAsync();
        return Ok();
    }
}
