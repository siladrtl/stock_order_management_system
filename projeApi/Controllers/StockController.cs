using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using projeApi.Data;
using projeApi.Models;
using projeApi.Models.DTOs.Stocks;
using System.Security.Claims;

namespace projeApi.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StockController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StockController(AppDbContext context)
        {
            _context = context;
        }

        // kullanici bilgisinin emailini claims'ten alma 
        private string GetCurrentUserEmail()
        {
            return User.FindFirstValue(ClaimTypes.Email) ?? "unknownsystem@local";
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll( 
     [FromQuery] string? itemName,
     [FromQuery] string? category,
     [FromQuery] bool onlyCritical = false)
        {
            var query = _context.Items
                .Include(i => i.Stock)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrEmpty(itemName))
                query = query.Where(i => i.ItemName.Contains(itemName));

            if (!string.IsNullOrEmpty(category))
                query = query.Where(i => i.Category != null && i.Category.Contains(category));

            if (onlyCritical)
                query = query.Where(i => i.Stock != null && i.Stock.Quantity < i.Stock.MinValue);

            var result = await query.Select(i => new ItemAndStockResponse
            {
                ItemID = i.ItemID,
                StockID = i.Stock != null ? i.Stock.StockID : 0,
                ItemName = i.ItemName,
                Description = i.Description,
                Category = i.Category,
                Quantity = i.Stock != null ? i.Stock.Quantity : 0,
                MinValue = i.Stock != null ? i.Stock.MinValue : 0
            }).ToListAsync();

            return Ok(result);
        }


        // yeni urun ve stok ekle
        [HttpPost("add")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add([FromBody] ItemAndStockResponse model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var email = GetCurrentUserEmail();

            var item = new Item
            {
                ItemName = model.ItemName,
                Description = model.Description,
                Category = model.Category,
                CreatedBy = email,
                CreatedDate = DateTime.Now,
            };

            var stock = new Stock
            {
                Quantity = model.Quantity,
                MinValue = model.MinValue,
                CreatedBy = email,
                CreatedDate = DateTime.Now,
                Item = item
            };

            _context.Items.Add(item);
            _context.Stocks.Add(stock);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Ürün ve stok başarıyla eklendi." });
        }

        // guncelleme
        [HttpPut("update")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update([FromBody] ItemAndStockResponse model)
        {
            if (model.ItemID <= 0) return BadRequest("Geçersiz ID");

            var email = GetCurrentUserEmail();

            var item = await _context.Items
                .Include(i => i.Stock)
                .FirstOrDefaultAsync(i => i.ItemID == model.ItemID);

            if (item == null)
                return NotFound("Ürün bulunamadı.");

            item.ItemName = model.ItemName;
            item.Description = model.Description;
            item.Category = model.Category;
            item.ModifiedBy = email;
            item.ModifiedDate = DateTime.Now;

            if (item.Stock == null)
            {
                item.Stock = new Stock
                {
                    Quantity = model.Quantity,
                    MinValue = model.MinValue,
                    CreatedBy = email,
                    CreatedDate = DateTime.Now,
                    ItemID = item.ItemID
                };
                _context.Stocks.Add(item.Stock);
            }
            else
            {
                item.Stock.Quantity = model.Quantity;
                item.Stock.MinValue = model.MinValue;
                item.Stock.ModifiedBy = email;
                item.Stock.ModifiedDate = DateTime.Now;
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Güncelleme başarılı." });
        }

        //  stok silme
        [HttpDelete("delete/{itemId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int itemId)
        {
            var item = await _context.Items
                .Include(i => i.Stock)
                .FirstOrDefaultAsync(i => i.ItemID == itemId);
            
            if (item == null)
                return NotFound("Ürün bulunamadı.");

            _context.Items.Remove(item);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Ürün silindi" });
        }
        [HttpGet("{itemId}")]
        [Authorize]
        public async Task<IActionResult> GetById(int itemId)
        {
            var item = await _context.Items
                .Include(i => i.Stock)
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.ItemID == itemId);

            if (item == null) return NotFound();

            return Ok(new ItemAndStockResponse
            {
                ItemID = item.ItemID,
                StockID = item.Stock?.StockID ?? 0,
                ItemName = item.ItemName,
                Description = item.Description,
                Category = item.Category,
                Quantity = item.Stock?.Quantity ?? 0,
                MinValue = item.Stock?.MinValue ?? 0
            });
        }

    }
}
