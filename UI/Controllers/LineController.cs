using AracBakim.Entities.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using UI.Models;

namespace UI.Controllers
{
    public class LineController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<LineController> _logger;

        public LineController(IHttpClientFactory httpClientFactory, ILogger<LineController> logger)
        {
            _httpClient = httpClientFactory.CreateClient("ApiClient");
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var token = HttpContext.Session.GetString("AuthToken");
                if (string.IsNullOrEmpty(token))
                {
                    return RedirectToAction("Login", "Auth");
                }

                _httpClient.DefaultRequestHeaders.Authorization = 
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.GetAsync("api/line");
                
                if (response.IsSuccessStatusCode)
                {
                    var jsonContent = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<LineDto>>>(jsonContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (apiResponse?.Success == true && apiResponse.Data != null)
                    {
                        return View(apiResponse.Data);
                    }
                }

                ViewBag.ErrorMessage = "Hatlar yüklenirken bir hata oluştu.";
                return View(new List<LineDto>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hatlar listelenirken hata oluştu");
                ViewBag.ErrorMessage = "Bir hata oluştu. Lütfen tekrar deneyin.";
                return View(new List<LineDto>());
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var token = HttpContext.Session.GetString("AuthToken");
                if (string.IsNullOrEmpty(token))
                {
                    return RedirectToAction("Login", "Auth");
                }

                _httpClient.DefaultRequestHeaders.Authorization = 
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.GetAsync($"api/line/{id}");
                
                if (response.IsSuccessStatusCode)
                {
                    var jsonContent = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<ApiResponse<LineDto>>(jsonContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (apiResponse?.Success == true && apiResponse.Data != null)
                    {
                        return View(apiResponse.Data);
                    }
                }

                TempData["ErrorMessage"] = "Hat bulunamadı.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"ID: {id} olan hat alınırken hata oluştu");
                TempData["ErrorMessage"] = "Bir hata oluştu. Lütfen tekrar deneyin.";
                return RedirectToAction("Index");
            }
        }

        public IActionResult Create()
        {
            return View(new LineCreateDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LineCreateDto lineCreateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(lineCreateDto);
                }

                var token = HttpContext.Session.GetString("AuthToken");
                if (string.IsNullOrEmpty(token))
                {
                    return RedirectToAction("Login", "Auth");
                }

                _httpClient.DefaultRequestHeaders.Authorization = 
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var json = JsonSerializer.Serialize(lineCreateDto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("api/line", content);
                
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Hat başarıyla oluşturuldu.";
                    return RedirectToAction("Index");
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    var errorResponse = JsonSerializer.Deserialize<ApiResponse<object>>(errorContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    
                    ModelState.AddModelError("LineId", errorResponse?.Message ?? "Bu hat ID'si zaten mevcut.");
                    return View(lineCreateDto);
                }
                else
                {
                    ModelState.AddModelError("", "Hat oluşturulurken bir hata oluştu.");
                    return View(lineCreateDto);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hat oluşturulurken hata oluştu");
                ModelState.AddModelError("", "Bir hata oluştu. Lütfen tekrar deneyin.");
                return View(lineCreateDto);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var token = HttpContext.Session.GetString("AuthToken");
                if (string.IsNullOrEmpty(token))
                {
                    return RedirectToAction("Login", "Auth");
                }

                _httpClient.DefaultRequestHeaders.Authorization = 
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.GetAsync($"api/line/{id}");
                
                if (response.IsSuccessStatusCode)
                {
                    var jsonContent = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<ApiResponse<LineDto>>(jsonContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (apiResponse?.Success == true && apiResponse.Data != null)
                    {
                        var updateDto = new LineUpdateDto
                        {
                            Id = apiResponse.Data.Id,
                            LineId = apiResponse.Data.LineId
                        };
                        return View(updateDto);
                    }
                }

                TempData["ErrorMessage"] = "Hat bulunamadı.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"ID: {id} olan hat alınırken hata oluştu");
                TempData["ErrorMessage"] = "Bir hata oluştu. Lütfen tekrar deneyin.";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(LineUpdateDto lineUpdateDto)
        {
            
            try
            {
                if (!ModelState.IsValid)
                    return View(lineUpdateDto);

                var token = HttpContext.Session.GetString("AuthToken");
                if (string.IsNullOrEmpty(token))
                    return RedirectToAction("Login", "Auth");

                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var handler = new JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(token);
                var userIdStr = jwt.Claims.FirstOrDefault(c =>
                                     c.Type == ClaimTypes.NameIdentifier ||
                                     c.Type == "nameid" ||
                                     c.Type == "sub" ||
                                     c.Type == "uid")
                                 ?.Value;

                if (!Guid.TryParse(userIdStr, out var userId))
                {
                    ModelState.AddModelError("", "Kullanıcı kimliği okunamadı.");
                    return View(lineUpdateDto);
                }

                var payload = new
                {
                    line = lineUpdateDto,
                    user = new { id = userId }   
                };

                var json = JsonSerializer.Serialize(payload,
                    new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"api/line/{lineUpdateDto.Id}", content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Hat başarıyla güncellendi.";
                    return RedirectToAction("Index");
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    var errorResponse = JsonSerializer.Deserialize<ApiResponse<object>>(errorContent,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    ModelState.AddModelError("LineId", errorResponse?.Message ?? "Bu hat ID'si zaten mevcut.");
                    return View(lineUpdateDto);
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    TempData["ErrorMessage"] = "Hat bulunamadı.";
                    return RedirectToAction("Index");
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    TempData["ErrorMessage"] = "Oturum süreniz dolmuş olabilir.";
                    return RedirectToAction("Login", "Auth");
                }
                else
                {
                    ModelState.AddModelError("", "Hat güncellenirken bir hata oluştu.");
                    return View(lineUpdateDto);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hat güncellenirken hata oluştu");
                ModelState.AddModelError("", "Bir hata oluştu. Lütfen tekrar deneyin.");
                return View(lineUpdateDto);
            }

        }

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var token = HttpContext.Session.GetString("AuthToken");
                if (string.IsNullOrEmpty(token))
                {
                    return RedirectToAction("Login", "Auth");
                }

                _httpClient.DefaultRequestHeaders.Authorization = 
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.GetAsync($"api/line/{id}");
                
                if (response.IsSuccessStatusCode)
                {
                    var jsonContent = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<ApiResponse<LineDto>>(jsonContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (apiResponse?.Success == true && apiResponse.Data != null)
                    {
                        return View(apiResponse.Data);
                    }
                }

                TempData["ErrorMessage"] = "Hat bulunamadı.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"ID: {id} olan hat alınırken hata oluştu");
                TempData["ErrorMessage"] = "Bir hata oluştu. Lütfen tekrar deneyin.";
                return RedirectToAction("Index");
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
           
            try
            {
                var token = HttpContext.Session.GetString("AuthToken");
                if (string.IsNullOrEmpty(token))
                    return RedirectToAction("Login", "Auth");

                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var handler = new JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(token);
                var userIdStr = jwt.Claims.FirstOrDefault(c =>
                                    c.Type == ClaimTypes.NameIdentifier ||
                                    c.Type == "nameid" ||
                                    c.Type == "sub"     ||
                                    c.Type == "uid")
                                ?.Value;

                if (!Guid.TryParse(userIdStr, out var userId))
                {
                    TempData["ErrorMessage"] = "Kullanıcı kimliği okunamadı.";
                    return RedirectToAction("Index");
                }

                var payload = new { id = userId }; 
                var json = JsonSerializer.Serialize(payload,
                            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var request = new HttpRequestMessage(HttpMethod.Delete, $"api/line/{id}")
                {
                    Content = content
                };

                var response = await _httpClient.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Hat başarıyla silindi.";
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    var errorResponse = JsonSerializer.Deserialize<ApiResponse<object>>(errorContent,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    TempData["ErrorMessage"] = errorResponse?.Message
                        ?? "Bu hatta bağlı kayıtlar olduğu için silinemedi.";
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    TempData["ErrorMessage"] = "Hat bulunamadı.";
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    TempData["ErrorMessage"] = "Oturum süreniz dolmuş olabilir.";
                    return RedirectToAction("Login", "Auth");
                }
                else
                {
                    TempData["ErrorMessage"] = "Hat silinirken bir hata oluştu.";
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hat silinirken hata oluştu");
                TempData["ErrorMessage"] = "Bir hata oluştu. Lütfen tekrar deneyin.";
                return RedirectToAction("Index");
            }

        }
    }

}
