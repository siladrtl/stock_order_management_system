using System.ComponentModel.DataAnnotations;

namespace projeWeb.Models.Auth
{
    public class ForgotPasswordEmailVm
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
    }

    public class ResetPasswordVm
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(4), MaxLength(6)]
        public string Code { get; set; } = string.Empty;

        [Required, MinLength(4)]
        public string NewPassword { get; set; } = string.Empty;

        [Compare(nameof(NewPassword))]
        public string NewPasswordConfirm { get; set; } = string.Empty;
    }
}
