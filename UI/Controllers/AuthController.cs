using Microsoft.AspNetCore.Mvc;
using AracBakim.Entities.DTOs;
using System.Text;
using System.Text.Json;

namespace UI.Controllers
{
    public class AuthController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IHttpClientFactory httpClientFactory, ILogger<AuthController> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            if (!ModelState.IsValid)
            {
                return View(loginDto);
            }

            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                var json = JsonSerializer.Serialize(loginDto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("api/auth/login", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var authResponse = JsonSerializer.Deserialize<AuthResponseDto>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (authResponse?.IsSuccess == true && !string.IsNullOrEmpty(authResponse.Token))
                    {
                        // Store token in session or cookie
                        HttpContext.Session.SetString("AuthToken", authResponse.Token);
                        HttpContext.Session.SetString("UserEmail", authResponse.User?.Email ?? "");
                        
                        TempData["SuccessMessage"] = "Başarıyla giriş yapıldı.";
                        return RedirectToAction("Index", "Home");
                    }
                }

                ModelState.AddModelError("", "Giriş başarısız. Lütfen bilgilerinizi kontrol edin.");
                return View(loginDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login error occurred");
                ModelState.AddModelError("", "Bir hata oluştu. Lütfen tekrar deneyin.");
                return View(loginDto);
            }
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            if (!ModelState.IsValid)
            {
                return View(registerDto);
            }

            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                var json = JsonSerializer.Serialize(registerDto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("api/auth/register", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var authResponse = JsonSerializer.Deserialize<AuthResponseDto>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (authResponse?.IsSuccess == true)
                    {
                        TempData["SuccessMessage"] = "Kayıt başarılı. Lütfen giriş yapın.";
                        return RedirectToAction(nameof(Login));
                    }
                }

                ModelState.AddModelError("", "Kayıt başarısız. Lütfen bilgilerinizi kontrol edin.");
                return View(registerDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Register error occurred");
                ModelState.AddModelError("", "Bir hata oluştu. Lütfen tekrar deneyin.");
                return View(registerDto);
            }
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["SuccessMessage"] = "Başarıyla çıkış yapıldı.";
            return RedirectToAction("Index", "Home");
        }
    }
}
