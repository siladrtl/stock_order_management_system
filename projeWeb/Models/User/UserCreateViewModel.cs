using System.ComponentModel.DataAnnotations;

namespace projeWeb.Models.User
{
    public class UserCreateViewModel
    {
        [Required, StringLength(50)]
        public string FirstName { get; set; } = "";

        [Required, StringLength(50)]
        public string LastName { get; set; } = "";

        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = "";

        [Required, MinLength(6), StringLength(100)]
        public string Password { get; set; } = "";
    }
}

