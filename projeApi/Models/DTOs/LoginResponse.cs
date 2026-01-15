namespace projeApi.Models.DTOs
{
    public class LoginResponse
    {
        public string Message { get; set; } = "Giriş başarılı.";
        public string Token { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Role { get; set; } = "";
    }
}
