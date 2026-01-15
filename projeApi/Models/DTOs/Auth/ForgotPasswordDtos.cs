namespace projeApi.Models.DTOs.Auth
{
    public class ForgotPasswordDtos
    {
        public class SendCodeRequest
        {
            public string Email { get; set; } = string.Empty;
        }

        public class ResetPasswordRequest
        {
            public string Email { get; set; } = string.Empty;
            public string Code { get; set; } = string.Empty;
            public string NewPassword { get; set; } = string.Empty;
            public string NewPasswordConfirm { get; set; } = string.Empty;
        }
    }

}
