using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using projeWeb.Models.Auth;

namespace projeWeb.Controllers
{
    public class PasswordController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private const string ApiBase = "https://localhost:7065/api";

        public PasswordController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public IActionResult Forgot() => View(new ForgotPasswordEmailVm());

        [HttpPost]
        public async Task<IActionResult> Forgot(ForgotPasswordEmailVm vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var client = _httpClientFactory.CreateClient();
            var content = new StringContent(JsonConvert.SerializeObject(new { email = vm.Email }), Encoding.UTF8, "application/json");
            var resp = await client.PostAsync($"{ApiBase}/password/send-code", content);

            if (!resp.IsSuccessStatusCode)
            {
                ViewBag.Error = "Kod gönderilemedi.Lütfen tekrar deneyin.";
                return View(vm);
            }

            TempData["Email"] = vm.Email;
            return RedirectToAction(nameof(Reset));
        }

        [HttpGet]
        public IActionResult Reset()
        {
            var email = TempData["Email"] as string ?? "";
            if (string.IsNullOrEmpty(email)) return RedirectToAction(nameof(Forgot));
            TempData.Keep("Email");
            return View(new ResetPasswordVm { Email = email });
        }

        [HttpPost]
        public async Task<IActionResult> Reset(ResetPasswordVm vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var client = _httpClientFactory.CreateClient();
            var payload = new { email = vm.Email, code = vm.Code, newPassword = vm.NewPassword, newPasswordConfirm = vm.NewPasswordConfirm };
            var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
            var resp = await client.PostAsync($"{ApiBase}/password/reset", content);

            if (!resp.IsSuccessStatusCode)
            {
                ViewBag.Error = "Kod geçersiz/süresi dolmuş olabilir.";
                return View(vm);
            }

            TempData.Remove("Email");
            return RedirectToAction("Login", "Auth");
        }
    }
}
