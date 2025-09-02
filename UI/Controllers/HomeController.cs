using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using AracBakim.Entities.DTOs;
using System.Text.Json;
using UI.Models;


namespace UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IHttpClientFactory httpClientFactory, ILogger<HomeController> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                
                // Load dashboard data
                ViewBag.VehicleCount = 0;
                ViewBag.MaintenanceCount = 0;
                ViewBag.TotalCost = 0m;
                ViewBag.ActiveMaintenanceCount = 0;
                ViewBag.RecentMaintenance = new List<object>();
                ViewBag.VehicleStatus = new List<object>();

                // Load vehicles
                var vehiclesResponse = await client.GetAsync("api/vehicle/details");
                if (vehiclesResponse.IsSuccessStatusCode)
                {
                    var vehiclesContent = await vehiclesResponse.Content.ReadAsStringAsync();
                    _logger.LogInformation("Vehicles API Response: {Response}", vehiclesContent);
                    
                    try
                    {
                        var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<VehicleDetailDto>>>(vehiclesContent, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                        
                        if (apiResponse?.Success == true && apiResponse.Data != null)
                        {
                            var vehicles = apiResponse.Data;
                            ViewBag.VehicleCount = vehicles.Count;
                            ViewBag.VehicleStatus = vehicles.Cast<object>().ToList();
                        }
                        else
                        {
                            _logger.LogWarning("Vehicles API returned unsuccessful response: {Message}", apiResponse?.Message);
                        }
                    }
                    catch (JsonException jsonEx)
                    {
                        _logger.LogError(jsonEx, "JSON deserialization error for vehicles. Raw content: {Content}", vehiclesContent);
                        ViewBag.VehicleCount = 0;
                        ViewBag.VehicleStatus = new List<object>();
                    }
                }
                else
                {
                    _logger.LogWarning("Vehicles API returned status code: {StatusCode}", vehiclesResponse.StatusCode);
                }

                // Load maintenance records
                var maintenanceResponse = await client.GetAsync("api/maintenance");
                if (maintenanceResponse.IsSuccessStatusCode)
                {
                    var maintenanceContent = await maintenanceResponse.Content.ReadAsStringAsync();
                    _logger.LogInformation("Maintenance API Response: {Response}", maintenanceContent);
                    
                    try
                    {
                        var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<MaintenanceDto>>>(maintenanceContent, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                        
                        if (apiResponse?.Success == true && apiResponse.Data != null)
                        {
                            var maintenances = apiResponse.Data;
                            ViewBag.MaintenanceCount = maintenances.Count;
                            ViewBag.TotalCost = maintenances.Sum(m => m.Cost);
                            ViewBag.ActiveMaintenanceCount = maintenances.Where(m => m.DateTime > DateTime.Now.AddDays(-30)).Count();
                            ViewBag.RecentMaintenance = maintenances.OrderByDescending(m => m.DateTime).Take(5).Cast<object>().ToList();
                        }
                        else
                        {
                            _logger.LogWarning("Maintenance API returned unsuccessful response: {Message}", apiResponse?.Message);
                        }
                    }
                    catch (JsonException jsonEx)
                    {
                        _logger.LogError(jsonEx, "JSON deserialization error for maintenance. Raw content: {Content}", maintenanceContent);
                        ViewBag.MaintenanceCount = 0;
                        ViewBag.TotalCost = 0m;
                        ViewBag.ActiveMaintenanceCount = 0;
                        ViewBag.RecentMaintenance = new List<object>();
                    }
                }
                else
                {
                    _logger.LogWarning("Maintenance API returned status code: {StatusCode}", maintenanceResponse.StatusCode);
                }

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading dashboard data");
                // Set default values on error
                ViewBag.VehicleCount = 0;
                ViewBag.MaintenanceCount = 0;
                ViewBag.TotalCost = 0m;
                ViewBag.ActiveMaintenanceCount = 0;
                ViewBag.RecentMaintenance = new List<object>();
                ViewBag.VehicleStatus = new List<object>();
                
                return View();
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
