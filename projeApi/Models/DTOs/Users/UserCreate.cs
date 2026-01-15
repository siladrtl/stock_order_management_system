using System.ComponentModel.DataAnnotations;

namespace projeApi.Models.DTOs
{
    public class UserCreate
    {
        [Required, StringLength(50)]
        public string FirstName { get; set; } = "";

        [Required, StringLength(50)]
        public string LastName { get; set; } = "";

        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = "";

        // ŞİMDİLİK düz metin (hash yok) — ileride hash'e geçebiliriz
        [Required, MinLength(6), StringLength(100)]
        public string Password { get; set; } = "";

    }
}
