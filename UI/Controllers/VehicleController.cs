using Microsoft.AspNetCore.Mvc;
using AracBakim.Entities.DTOs;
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

        // GET: Vehicle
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

        // GET: Vehicle/Details/5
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

        // GET: Vehicle/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Vehicle/Create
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
                
                // Convert VehicleCreateDto to VehicleDto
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

        // GET: Vehicle/Edit/5
        public async Task<IActionResult> Edit(int id)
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
                        var vehicle = apiResponse.Data;
                        var updateDto = new VehicleUpdateDto
                        {
                            Id = vehicle.Id,
                            DoorNo = vehicle.DoorNo,
                            LineId = vehicle.LineId,
                            NumberPlate = vehicle.NumberPlate
                        };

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

        // POST: Vehicle/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, VehicleUpdateDto vehicleUpdateDto)
        {
            if (id != vehicleUpdateDto.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(vehicleUpdateDto);
            }

            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                
                // Convert VehicleUpdateDto to VehicleDto
                var vehicleDto = new VehicleDto
                {
                    Id = vehicleUpdateDto.Id,
                    DoorNo = vehicleUpdateDto.DoorNo,
                    LineId = vehicleUpdateDto.LineId,
                    NumberPlate = vehicleUpdateDto.NumberPlate
                };
                
                var json = JsonSerializer.Serialize(vehicleDto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PutAsync($"api/vehicle/{id}", content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Araç başarıyla güncellendi.";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", "Araç güncellenemedi.");
                return View(vehicleUpdateDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating vehicle");
                ModelState.AddModelError("", "Bir hata oluştu. Lütfen tekrar deneyin.");
                return View(vehicleUpdateDto);
            }
        }

        // GET: Vehicle/Delete/5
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

        // POST: Vehicle/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                var response = await client.DeleteAsync($"api/vehicle/{id}");

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Araç başarıyla silindi.";
                    return RedirectToAction(nameof(Index));
                }

                TempData["ErrorMessage"] = "Araç silinemedi.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting vehicle");
                TempData["ErrorMessage"] = "Bir hata oluştu.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Vehicle/CreateTestData
        [HttpPost]
        public async Task<IActionResult> CreateTestData()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                
                // Test araçları oluştur
                var testVehicles = new List<VehicleDto>
                {
                    new VehicleDto { DoorNo = "A58", LineId = "L1", NumberPlate = "34AB34" },
                    new VehicleDto { DoorNo = "A57", LineId = "L2", NumberPlate = "34EG57" },
                    new VehicleDto { DoorNo = "A59", LineId = "L3", NumberPlate = "34CD89" }
                };

                int successCount = 0;
                foreach (var vehicle in testVehicles)
                {
                    try
                    {
                        var json = JsonSerializer.Serialize(vehicle);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");
                        var response = await client.PostAsync("api/vehicle", content);
                        
                        if (response.IsSuccessStatusCode)
                        {
                            successCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error creating test vehicle: {Vehicle}", vehicle.NumberPlate);
                    }
                }

                if (successCount > 0)
                {
                    TempData["SuccessMessage"] = $"{successCount} adet test aracı başarıyla oluşturuldu.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Test araçları oluşturulamadı.";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating test data");
                TempData["ErrorMessage"] = "Test verisi oluşturulurken bir hata oluştu.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
