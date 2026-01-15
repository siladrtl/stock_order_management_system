using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using projeApi.Data;
using projeApi.Models.DTOs.Auth;
using projeApi.Services;
using static projeApi.Models.DTOs.Auth.ForgotPasswordDtos;

namespace projeApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PasswordController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IDistributedCache _cache;
        private readonly IEmailSenderService _email;

        public PasswordController(AppDbContext db, IDistributedCache cache, IEmailSenderService email)
        {
            _db = db;
            _cache = cache;
            _email = email;
        }

        private static string CacheKey(string email) => $"pwdreset:{email.Trim().ToLower()}";

        private static string GenerateCode(int digits = 4)
        {
            var rng = new Random();
            return rng.Next((int)Math.Pow(10, digits - 1), (int)Math.Pow(10, digits) - 1).ToString();
        }

        [HttpPost("send-code")]
        public async Task<IActionResult> SendCode([FromBody] SendCodeRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Email)) return BadRequest("Email zorunludur.");

            var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == req.Email);
            if (user == null) return Ok(); // bilgi sızdırma

            var code = GenerateCode(4);
            await _cache.SetStringAsync(CacheKey(req.Email), code,
                new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10) });

            await _email.SendEmailAsync(req.Email, "Şifre Sıfırlama Kodu",
                $"<p>Doğrulama kodunuz: <b>{code}</b><br/>(10 dakika geçerlidir)</p>");

            return Ok();
        }

        [HttpPost("reset")]
        public async Task<IActionResult> Reset([FromBody] ResetPasswordRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Email) ||
                string.IsNullOrWhiteSpace(req.Code) ||
                string.IsNullOrWhiteSpace(req.NewPassword))
                return BadRequest("Tüm alanlar zorunlu.");

            if (req.NewPassword != req.NewPasswordConfirm)
                return BadRequest("Parola tekrarı eşleşmiyor.");

            var cached = await _cache.GetStringAsync(CacheKey(req.Email));
            if (string.IsNullOrWhiteSpace(cached)) return BadRequest("Kod geçersiz veya süresi dolmuş.");
            if (!string.Equals(cached, req.Code.Trim(), StringComparison.Ordinal)) return BadRequest("Kod hatalı.");

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == req.Email);
            if (user != null)
            {
                user.Password = req.NewPassword; 
                user.ModifiedBy = "system@passwordreset";
                user.ModifiedDate = DateTime.Now;
                await _db.SaveChangesAsync();
            }

            await _cache.RemoveAsync(CacheKey(req.Email));
            return Ok();
        }
    }
}
