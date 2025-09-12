using AracBakim.Entities.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using UI.Models;

namespace UI.Controllers
{
    public class MaintenanceController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<MaintenanceController> _logger;

        public MaintenanceController(IHttpClientFactory httpClientFactory, ILogger<MaintenanceController> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
  
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
                
                var response = await client.GetAsync("api/maintenance/with-vehicle-details", cts.Token);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<MaintenanceWithVehicleDto>>>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    
                    if (apiResponse?.Success == true && apiResponse.Data != null)
                    {
                        return View(apiResponse.Data);
                    }
                    
                    return View(new List<MaintenanceWithVehicleDto>());
                }

                TempData["ErrorMessage"] = $"Bakım kayıtları yüklenirken bir hata oluştu. Status: {response.StatusCode}";
                return View(new List<MaintenanceWithVehicleDto>());
            }
            catch (TaskCanceledException)
            {
                TempData["ErrorMessage"] = "İstek zaman aşımına uğradı. Lütfen tekrar deneyin.";
                return View(new List<MaintenanceWithVehicleDto>());
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request error loading maintenance records");
                TempData["ErrorMessage"] = "API'ye bağlanırken hata oluştu. Lütfen bağlantınızı kontrol edin.";
                return View(new List<MaintenanceWithVehicleDto>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading maintenance records");
                TempData["ErrorMessage"] = "Beklenmeyen bir hata oluştu.";
                return View(new List<MaintenanceWithVehicleDto>());
            }
        }

        public async Task<IActionResult> Create()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                var response = await client.GetAsync("api/vehicle");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<VehicleDto>>>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    
                    if (apiResponse?.Success == true && apiResponse.Data != null)
                    {
                        ViewBag.Vehicles = apiResponse.Data;
                    }
                    else
                    {
                        ViewBag.Vehicles = new List<VehicleDto>();
                        TempData["WarningMessage"] = "Araç listesi yüklenemedi.";
                    }
                }
                else
                {
                    ViewBag.Vehicles = new List<VehicleDto>();
                    TempData["ErrorMessage"] = "Araç listesi yüklenirken bir hata oluştu.";
                }

                return View(new MaintenanceCreateDto { DateTime = DateTime.Today });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading vehicles for maintenance create");
                ViewBag.Vehicles = new List<VehicleDto>();
                TempData["ErrorMessage"] = "Araç listesi yüklenirken bir hata oluştu.";
                return View(new MaintenanceCreateDto { DateTime = DateTime.Today });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MaintenanceCreateDto maintenanceCreateDto)
        {
            if (!ModelState.IsValid)
            {
         
                await LoadVehiclesForViewBag();
                return View(maintenanceCreateDto);
            }


            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                
                var json = JsonSerializer.Serialize(maintenanceCreateDto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("api/maintenance", content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Bakım kaydı başarıyla oluşturuldu.";
                    return RedirectToAction(nameof(Index));
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                try
                {
                    var errorResponse = JsonSerializer.Deserialize<ApiResponse<object>>(errorContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    
                    if (errorResponse?.Message != null)
                    {
                        ModelState.AddModelError("", errorResponse.Message);
                    }
                    else
                    {
                        ModelState.AddModelError("", "Bakım kaydı oluşturulamadı.");
                    }
                }
                catch
                {
                    ModelState.AddModelError("", "Bakım kaydı oluşturulamadı.");
                }

                await LoadVehiclesForViewBag();
                return View(maintenanceCreateDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating maintenance record");
                ModelState.AddModelError("", "Bir hata oluştu. Lütfen tekrar deneyin.");
                await LoadVehiclesForViewBag();
                return View(maintenanceCreateDto);
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                var response = await client.GetAsync($"api/maintenance/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<ApiResponse<MaintenanceDto>>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    
                    if (apiResponse?.Success == true && apiResponse.Data != null)
                    {
                        return View(apiResponse.Data);
                    }
                    
                    TempData["ErrorMessage"] = "Bakım kaydı bulunamadı.";
                    return RedirectToAction(nameof(Index));
                }

                TempData["ErrorMessage"] = "Bakım kaydı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading maintenance details");
                TempData["ErrorMessage"] = "Bir hata oluştu.";
                return RedirectToAction(nameof(Index));
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                
                var maintenanceResponse = await client.GetAsync($"api/maintenance/{id}");
                if (!maintenanceResponse.IsSuccessStatusCode)
                {
                    TempData["ErrorMessage"] = "Bakım kaydı bulunamadı.";
                    return RedirectToAction(nameof(Index));
                }

                var maintenanceContent = await maintenanceResponse.Content.ReadAsStringAsync();
                var maintenanceApiResponse = JsonSerializer.Deserialize<ApiResponse<MaintenanceDto>>(maintenanceContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                
                if (maintenanceApiResponse?.Success != true || maintenanceApiResponse.Data == null)
                {
                    TempData["ErrorMessage"] = "Bakım kaydı bulunamadı.";
                    return RedirectToAction(nameof(Index));
                }
                
                var maintenance = maintenanceApiResponse.Data;

                await LoadVehiclesForViewBag();

                var updateDto = new MaintenanceUpdateDto
                {
                    Id = maintenance.Id,
                    DateTime = maintenance.DateTime,
                    Description = maintenance.Description,
                    Cost = maintenance.Cost,
                    VehicleId = maintenance.VehicleId,
                    
                };

                return View(updateDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading maintenance for edit");
                TempData["ErrorMessage"] = "Bir hata oluştu.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MaintenanceUpdateDto maintenanceUpdateDto)
        {
            
            if (id != maintenanceUpdateDto.Id)
                return NotFound();

            if (!ModelState.IsValid)
            {
                await LoadVehiclesForViewBag();
                return View(maintenanceUpdateDto);
            }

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
                    await LoadVehiclesForViewBag();
                    return View(maintenanceUpdateDto);
                }

                var payload = new
                {
                    maintenance = maintenanceUpdateDto,
                    user = new { id = userId }  
                };

                var json = JsonSerializer.Serialize(
                    payload,
                    new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PutAsync($"api/maintenance/{id}", content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Bakım kaydı başarıyla güncellendi.";
                    return RedirectToAction(nameof(Index));
                }

                
                var errorContent = await response.Content.ReadAsStringAsync();
                try
                {
                    var errorResponse = JsonSerializer.Deserialize<ApiResponse<object>>(errorContent,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    ModelState.AddModelError("", errorResponse?.Message ?? "Bakım kaydı güncellenemedi.");
                }
                catch
                {
                    ModelState.AddModelError("", "Bakım kaydı güncellenemedi.");
                }

                await LoadVehiclesForViewBag();
                return View(maintenanceUpdateDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating maintenance record");
                ModelState.AddModelError("", "Bir hata oluştu. Lütfen tekrar deneyin.");
                await LoadVehiclesForViewBag();
                return View(maintenanceUpdateDto);
            }

        }

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                var response = await client.GetAsync($"api/maintenance/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<ApiResponse<MaintenanceDto>>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    
                    if (apiResponse?.Success == true && apiResponse.Data != null)
                    {
                        return View(apiResponse.Data);
                    }
                    
                    TempData["ErrorMessage"] = "Bakım kaydı bulunamadı.";
                    return RedirectToAction(nameof(Index));
                }

                TempData["ErrorMessage"] = "Bakım kaydı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading maintenance for delete");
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
                var json = JsonSerializer.Serialize(
                    body,
                    new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var request = new HttpRequestMessage(HttpMethod.Delete, $"api/maintenance/{id}")
                {
                    Content = content
                };

                var response = await client.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Bakım kaydı başarıyla silindi.";
                    return RedirectToAction(nameof(Index));
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                try
                {
                    var errorResponse = JsonSerializer.Deserialize<ApiResponse<object>>(errorContent,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    TempData["ErrorMessage"] = errorResponse?.Message
                        ?? $"Bakım kaydı silinemedi. HTTP Status: {response.StatusCode}";
                }
                catch
                {
                    TempData["ErrorMessage"] = $"Bakım kaydı silinemedi. HTTP Status: {response.StatusCode}";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting maintenance record");
                TempData["ErrorMessage"] = "Bir hata oluştu.";
                return RedirectToAction(nameof(Index));
            }

        }


        private async Task LoadVehiclesForViewBag()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                var response = await client.GetAsync("api/vehicle");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<VehicleDto>>>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    
                    if (apiResponse?.Success == true && apiResponse.Data != null)
                    {
                        ViewBag.Vehicles = apiResponse.Data;
                    }
                    else
                    {
                        ViewBag.Vehicles = new List<VehicleDto>();
                    }
                }
                else
                {
                    ViewBag.Vehicles = new List<VehicleDto>();
                }
            }
            catch
            {
                ViewBag.Vehicles = new List<VehicleDto>();
            }
        }
    }
}
