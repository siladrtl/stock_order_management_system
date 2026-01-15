using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using projeApi.Data;
using projeApi.Models;
using projeApi.Models.DTOs;
using System.Security.Claims;

namespace projeApi.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles ="Admin")] 
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;
        public UserController(AppDbContext context) => _context = context;

        private string GetCurrentUserEmail()
        {
            return User.FindFirstValue(ClaimTypes.Email) ?? "unknown@system.local";
        }

        // personel listesi 
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserList>>> List([FromQuery] string? search)
        {
            var query = _context.Users
                .AsNoTracking()
                .Include(u => u.Role) // role tablosu ile iliski kuruldu
                .Where(u => u.Role.RoleName == "Personel"); // sadece Personel'leri getir

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                query = query.Where(u =>
                    EF.Functions.Like(u.FirstName, $"%{s}%") ||
                    EF.Functions.Like(u.LastName, $"%{s}%"));
            }

            var data = await query
                .OrderBy(u => u.FirstName).ThenBy(u => u.LastName)
                .Select(u => new UserList
                {
                    UserID = u.UserID,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email
                })
                .ToListAsync();

            return Ok(data);
        }

        // personel bilgisi
        [HttpGet("{id:int}")]
        public async Task<ActionResult<UserList>> Get(int id)
        {
            var user = await _context.Users
                .AsNoTracking()
                .Include(x => x.Role)
                .Where(x => x.UserID == id && x.Role.RoleName == "Personel")
                .Select(x => new UserList
                {
                    UserID = x.UserID,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    Email = x.Email
                })
                .FirstOrDefaultAsync();

            return user is null ? NotFound() : Ok(user);
        }

        // personel olustur
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] UserCreate dto)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var email = dto.Email.Trim();
            if (await _context.Users.AnyAsync(x => x.Email == email))
                return Conflict(new { message = "Bu e-posta ile kayıtlı kullanıcı zaten var." });

            var personelRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == "Personel");
            if (personelRole == null)
                return BadRequest(new { message = "Personel rolü sistemde tanımlı değil." });

            var user = new User
            {
                FirstName = dto.FirstName.Trim(),
                LastName = dto.LastName.Trim(),
                Email = email,
                Password = dto.Password, // (Not: Üretimde hash'leyin)
                RoleID = personelRole.RoleID,
                CreatedBy = GetCurrentUserEmail(),
                CreatedDate = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var payload = new
            {
                message = "Personel başarıyla eklendi.",
                userID = user.UserID,
                fullName = $"{user.FirstName} {user.LastName}",
                email = user.Email
            };

            // 201 Created + Location: /api/user/{id} + JSON body
            return CreatedAtAction(nameof(Get), new { id = user.UserID }, payload);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> Update(int id, [FromBody] UserUpdate dto)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserID == id && u.Role.RoleName == "Personel");

            if (user == null)
                return NotFound();

            user.FirstName = dto.FirstName.Trim();
            user.LastName = dto.LastName.Trim();
            user.Email = dto.Email.Trim();

            if (!string.IsNullOrWhiteSpace(dto.Password))
                user.Password = dto.Password;

            user.ModifiedBy = GetCurrentUserEmail();
            user.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            // 🟢 Burada artık 200 OK ve mesaj dönüyoruz
            return Ok(new
            {
                message = "Personel bilgisi başarıyla güncellendi.",
                fullName = $"{user.FirstName} {user.LastName}",
                email = user.Email
            });
        }

        // Personel Sil
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserID == id && u.Role.RoleName == "Personel");

            if (user == null)
                return NotFound();

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            // ✅ Artık mesaj dönüyoruz
            return Ok(new
            {
                message = "Personel başarıyla silindi."
            });
        }

    }
}
