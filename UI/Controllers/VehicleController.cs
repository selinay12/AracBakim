using AracBakim.Entities.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using UI.Models;

namespace UI.Controllers
{
    public class VehicleController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<VehicleController> _logger;

        public VehicleController(IHttpClientFactory httpClientFactory, ILogger<VehicleController> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }


        public async Task<IActionResult> Index()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                _logger.LogInformation("Fetching vehicles from API...");
                
                var response = await client.GetAsync("api/vehicle/details");
                _logger.LogInformation("API Response Status: {StatusCode}", response.StatusCode);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogInformation("API Response Content: {Content}", content);
                    
                    try
                    {
                        var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<VehicleDetailDto>>>(content, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                        
                        if (apiResponse?.Success == true && apiResponse.Data != null)
                        {
                            _logger.LogInformation("Successfully loaded {Count} vehicles", apiResponse.Data.Count);
                            return View(apiResponse.Data);
                        }
                        else
                        {
                            _logger.LogWarning("API returned unsuccessful response: {Message}", apiResponse?.Message);
                            TempData["ErrorMessage"] = $"API Hatası: {apiResponse?.Message}";
                            return View(new List<VehicleDetailDto>());
                        }
                    }
                    catch (JsonException jsonEx)
                    {
                        _logger.LogError(jsonEx, "JSON deserialization error. Raw content: {Content}", content);
                        TempData["ErrorMessage"] = "Veri formatı hatası oluştu.";
                        return View(new List<VehicleDetailDto>());
                    }
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning("API returned error status: {StatusCode}, Content: {Content}", response.StatusCode, errorContent);
                    TempData["ErrorMessage"] = $"API Hatası: {response.StatusCode} - {errorContent}";
                    return View(new List<VehicleDetailDto>());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading vehicles");
                TempData["ErrorMessage"] = $"Bir hata oluştu: {ex.Message}";
                return View(new List<VehicleDetailDto>());
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                var response = await client.GetAsync($"api/vehicle/{id}/details");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<ApiResponse<VehicleDetailDto>>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    
                    if (apiResponse?.Success == true && apiResponse.Data != null)
                    {
                        return View(apiResponse.Data);
                    }
                    
                    TempData["ErrorMessage"] = "Araç bulunamadı.";
                    return RedirectToAction(nameof(Index));
                }

                TempData["ErrorMessage"] = "Araç bulunamadı.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading vehicle details");
                TempData["ErrorMessage"] = "Bir hata oluştu.";
                return RedirectToAction(nameof(Index));
            }
        }

        public async Task<IActionResult> Create()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                var response = await client.GetAsync("api/line");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<LineDto>>>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (apiResponse?.Success == true && apiResponse.Data != null)
                    {
                        ViewBag.Lines = apiResponse.Data.Select(l => new { Value = l.Id, Text = l.LineId }).ToList();
                    }
                    else
                    {
                        ViewBag.Lines = new List<object>();
                    }
                }
                else
                {
                    ViewBag.Lines = new List<object>();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading lines for vehicle create");
                ViewBag.Lines = new List<object>();
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VehicleCreateDto vehicleCreateDto)
        {
            if (!ModelState.IsValid)
            {
                return View(vehicleCreateDto);
            }

            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                
                var vehicleDto = new VehicleDto
                {
                    DoorNo = vehicleCreateDto.DoorNo,
                    LineId = vehicleCreateDto.LineId,
                    NumberPlate = vehicleCreateDto.NumberPlate
                };
                
                var json = JsonSerializer.Serialize(vehicleDto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("api/vehicle", content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Araç başarıyla oluşturuldu.";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", "Araç oluşturulamadı.");
                return View(vehicleCreateDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating vehicle");
                ModelState.AddModelError("", "Bir hata oluştu. Lütfen tekrar deneyin.");
                return View(vehicleCreateDto);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                
                var vehicleResponse = await client.GetAsync($"api/vehicle/{id}");
                
                var linesResponse = await client.GetAsync("api/line");

                if (vehicleResponse.IsSuccessStatusCode)
                {
                    var vehicleContent = await vehicleResponse.Content.ReadAsStringAsync();
                    var vehicleApiResponse = JsonSerializer.Deserialize<ApiResponse<VehicleDto>>(vehicleContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    
                    if (vehicleApiResponse?.Success == true && vehicleApiResponse.Data != null)
                    {
                        var vehicle = vehicleApiResponse.Data;
                        var updateDto = new VehicleUpdateDto
                        {
                            Id = vehicle.Id,
                            DoorNo = vehicle.DoorNo,
                            LineId = vehicle.LineId,
                            NumberPlate = vehicle.NumberPlate
                        };

                        // Hat listesini ViewBag'e ekle
                        if (linesResponse.IsSuccessStatusCode)
                        {
                            var linesContent = await linesResponse.Content.ReadAsStringAsync();
                            var linesApiResponse = JsonSerializer.Deserialize<ApiResponse<List<LineDto>>>(linesContent, new JsonSerializerOptions
                            {
                                PropertyNameCaseInsensitive = true
                            });

                            if (linesApiResponse?.Success == true && linesApiResponse.Data != null)
                            {
                                ViewBag.Lines = linesApiResponse.Data.Select(l => new { Value = l.Id, Text = l.LineId }).ToList();
                            }
                            else
                            {
                                ViewBag.Lines = new List<object>();
                            }
                        }
                        else
                        {
                            ViewBag.Lines = new List<object>();
                        }

                        return View(updateDto);
                    }
                    
                    TempData["ErrorMessage"] = "Araç bulunamadı.";
                    return RedirectToAction(nameof(Index));
                }

                TempData["ErrorMessage"] = "Araç bulunamadı.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading vehicle for edit");
                TempData["ErrorMessage"] = "Bir hata oluştu.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, VehicleUpdateDto vehicleUpdateDto)
        {
            if (id != vehicleUpdateDto.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(vehicleUpdateDto);

            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");

                var token = HttpContext.Session.GetString("AuthToken");
                if (string.IsNullOrEmpty(token))
                    return RedirectToAction("Login", "Auth");
                client.DefaultRequestHeaders.Authorization =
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
                    return View(vehicleUpdateDto);
                }

                var payload = new
                {
                    vehicle = vehicleUpdateDto,   
                    user = new { id = userId } 
                };

                var json = JsonSerializer.Serialize(payload,
                    new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PutAsync($"api/vehicle/{id}", content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Araç başarıyla güncellendi.";
                    return RedirectToAction(nameof(Index));
                }

                // Hata mesajını mümkünse API’den al
                var err = await response.Content.ReadAsStringAsync();
                try
                {
                    var apiErr = JsonSerializer.Deserialize<ApiResponse<object>>(err,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    ModelState.AddModelError("", apiErr?.Message ?? "Araç güncellenemedi.");
                }
                catch
                {
                    ModelState.AddModelError("", "Araç güncellenemedi.");
                }

                return View(vehicleUpdateDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating vehicle");
                ModelState.AddModelError("", "Bir hata oluştu. Lütfen tekrar deneyin.");
                return View(vehicleUpdateDto);
            }

        }

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                var response = await client.GetAsync($"api/vehicle/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<ApiResponse<VehicleDto>>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    
                    if (apiResponse?.Success == true && apiResponse.Data != null)
                    {
                        return View(apiResponse.Data);
                    }
                    
                    TempData["ErrorMessage"] = "Araç bulunamadı.";
                    return RedirectToAction(nameof(Index));
                }

                TempData["ErrorMessage"] = "Araç bulunamadı.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading vehicle for delete");
                TempData["ErrorMessage"] = "Bir hata oluştu.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
          
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");

                var token = HttpContext.Session.GetString("AuthToken");
                if (string.IsNullOrEmpty(token))
                    return RedirectToAction("Login", "Auth");
                client.DefaultRequestHeaders.Authorization =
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
                    TempData["ErrorMessage"] = "Kullanıcı kimliği okunamadı.";
                    return RedirectToAction(nameof(Index));
                }

                var body = new { id = userId };
                var json = JsonSerializer.Serialize(body,
                    new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var request = new HttpRequestMessage(HttpMethod.Delete, $"api/vehicle/{id}")
                {
                    Content = content
                };

                var response = await client.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Araç başarıyla silindi.";
                    return RedirectToAction(nameof(Index));
                }

                var err = await response.Content.ReadAsStringAsync();
                try
                {
                    var apiErr = JsonSerializer.Deserialize<ApiResponse<object>>(err,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    TempData["ErrorMessage"] = apiErr?.Message ?? "Araç silinemedi.";
                }
                catch
                {
                    TempData["ErrorMessage"] = $"Araç silinemedi. HTTP Status: {response.StatusCode}";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting vehicle");
                TempData["ErrorMessage"] = "Bir hata oluştu.";
                return RedirectToAction(nameof(Index));
            }

        }
    }
}
