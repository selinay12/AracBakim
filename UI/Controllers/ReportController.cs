using Microsoft.AspNetCore.Mvc;
using AracBakim.Entities.DTOs;
using System.Text.Json;
using UI.Models;

namespace UI.Controllers
{
    public class ReportController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<ReportController> _logger;

        public ReportController(IHttpClientFactory httpClientFactory, ILogger<ReportController> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        // GET: Report
        public IActionResult Index()
        {
            return View();
        }

        // GET: Report/VehicleReport
        public async Task<IActionResult> VehicleReport(int? vehicleId = null)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                
                // Load vehicles for dropdown
                var vehiclesResponse = await client.GetAsync("api/vehicle/details");
                var vehicles = new List<VehicleDetailDto>();
                
                if (vehiclesResponse.IsSuccessStatusCode)
                {
                    var vehiclesContent = await vehiclesResponse.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<VehicleDetailDto>>>(vehiclesContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    vehicles = apiResponse?.Success == true && apiResponse.Data != null ? apiResponse.Data : new List<VehicleDetailDto>();
                }
                
                ViewBag.Vehicles = vehicles ?? new List<VehicleDetailDto>();

                // If vehicleId is provided, load the report
                if (vehicleId.HasValue)
                {
                    var reportResponse = await client.GetAsync($"api/maintenance/vehicle-report/{vehicleId.Value}");
                    if (reportResponse.IsSuccessStatusCode)
                    {
                        var reportContent = await reportResponse.Content.ReadAsStringAsync();
                        var vehicleReport = JsonSerializer.Deserialize<VehicleCostReportDto>(reportContent, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                        ViewBag.VehicleReport = vehicleReport;
                    }
                }

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading vehicle report");
                TempData["ErrorMessage"] = "Rapor yüklenirken bir hata oluştu.";
                ViewBag.Vehicles = new List<VehicleDetailDto>();
                return View();
            }
        }

        // POST: Report/VehicleReport
        [HttpPost]
        public async Task<IActionResult> VehicleReport(ReportFilterDto filter)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                
                // Load vehicles for dropdown
                var vehiclesResponse = await client.GetAsync("api/vehicle/details");
                var vehicles = new List<VehicleDetailDto>();
                
                if (vehiclesResponse.IsSuccessStatusCode)
                {
                    var vehiclesContent = await vehiclesResponse.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<VehicleDetailDto>>>(vehiclesContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    vehicles = apiResponse?.Success == true && apiResponse.Data != null ? apiResponse.Data : new List<VehicleDetailDto>();
                }
                
                ViewBag.Vehicles = vehicles ?? new List<VehicleDetailDto>();

                // Load vehicle report
                if (filter.VehicleId.HasValue)
                {
                    var reportResponse = await client.GetAsync($"api/maintenance/vehicle-report/{filter.VehicleId.Value}");
                    if (reportResponse.IsSuccessStatusCode)
                    {
                        var reportContent = await reportResponse.Content.ReadAsStringAsync();
                        var vehicleReport = JsonSerializer.Deserialize<VehicleCostReportDto>(reportContent, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                        ViewBag.VehicleReport = vehicleReport;
                    }
                }

                return View(filter);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading vehicle report");
                TempData["ErrorMessage"] = "Rapor yüklenirken bir hata oluştu.";
                ViewBag.Vehicles = new List<VehicleDetailDto>();
                return View(filter);
            }
        }

        // GET: Report/YearlyReport
        public async Task<IActionResult> YearlyReport(int? year = null)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                
                // Set default year to current year if not provided
                if (!year.HasValue)
                {
                    year = DateTime.Now.Year;
                }
                
                ViewBag.SelectedYear = year.Value;
                ViewBag.Years = Enumerable.Range(DateTime.Now.Year - 10, 11).ToList();

                // Load yearly report
                var reportResponse = await client.GetAsync($"api/maintenance/yearly-report/{year.Value}");
                if (reportResponse.IsSuccessStatusCode)
                {
                    var reportContent = await reportResponse.Content.ReadAsStringAsync();
                    var yearlyReport = JsonSerializer.Deserialize<YearlyCostReportDto>(reportContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    ViewBag.YearlyReport = yearlyReport;
                }

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading yearly report");
                TempData["ErrorMessage"] = "Rapor yüklenirken bir hata oluştu.";
                ViewBag.SelectedYear = DateTime.Now.Year;
                ViewBag.Years = Enumerable.Range(DateTime.Now.Year - 10, 11).ToList();
                return View();
            }
        }

        // POST: Report/YearlyReport
        [HttpPost]
        public async Task<IActionResult> YearlyReport(ReportFilterDto filter)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                
                // Set default year to current year if not provided
                if (!filter.Year.HasValue)
                {
                    filter.Year = DateTime.Now.Year;
                }
                
                ViewBag.SelectedYear = filter.Year.Value;
                ViewBag.Years = Enumerable.Range(DateTime.Now.Year - 10, 11).ToList();

                // Load yearly report
                var reportResponse = await client.GetAsync($"api/maintenance/yearly-report/{filter.Year.Value}");
                if (reportResponse.IsSuccessStatusCode)
                {
                    var reportContent = await reportResponse.Content.ReadAsStringAsync();
                    var yearlyReport = JsonSerializer.Deserialize<YearlyCostReportDto>(reportContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    ViewBag.YearlyReport = yearlyReport;
                }

                return View(filter);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading yearly report");
                TempData["ErrorMessage"] = "Rapor yüklenirken bir hata oluştu.";
                ViewBag.SelectedYear = filter.Year ?? DateTime.Now.Year;
                ViewBag.Years = Enumerable.Range(DateTime.Now.Year - 10, 11).ToList();
                return View(filter);
            }
        }

        // GET: Report/ComparisonReport
        public async Task<IActionResult> ComparisonReport()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                
                // Load vehicles for dropdown
                var vehiclesResponse = await client.GetAsync("api/vehicle/details");
                var vehicles = new List<VehicleDetailDto>();
                
                if (vehiclesResponse.IsSuccessStatusCode)
                {
                    var vehiclesContent = await vehiclesResponse.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<VehicleDetailDto>>>(vehiclesContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    vehicles = apiResponse?.Success == true && apiResponse.Data != null ? apiResponse.Data : new List<VehicleDetailDto>();
                }
                
                ViewBag.Vehicles = vehicles ?? new List<VehicleDetailDto>();
                ViewBag.Years = Enumerable.Range(DateTime.Now.Year - 10, 11).ToList();

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading comparison report");
                TempData["ErrorMessage"] = "Rapor yüklenirken bir hata oluştu.";
                ViewBag.Vehicles = new List<VehicleDetailDto>();
                ViewBag.Years = Enumerable.Range(DateTime.Now.Year - 10, 11).ToList();
                return View();
            }
        }

        // POST: Report/ComparisonReport
        [HttpPost]
        public async Task<IActionResult> ComparisonReport(ReportFilterDto filter)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                
                // Load vehicles for dropdown
                var vehiclesResponse = await client.GetAsync("api/vehicle/details");
                var vehicles = new List<VehicleDetailDto>();
                
                if (vehiclesResponse.IsSuccessStatusCode)
                {
                    var vehiclesContent = await vehiclesResponse.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<VehicleDetailDto>>>(vehiclesContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    vehicles = apiResponse?.Success == true && apiResponse.Data != null ? apiResponse.Data : new List<VehicleDetailDto>();
                }
                
                ViewBag.Vehicles = vehicles ?? new List<VehicleDetailDto>();
                ViewBag.Years = Enumerable.Range(DateTime.Now.Year - 10, 11).ToList();

                var reports = new List<object>();

                // Load vehicle report if vehicle is selected
                if (filter.VehicleId.HasValue)
                {
                    var vehicleReportResponse = await client.GetAsync($"api/maintenance/vehicle-report/{filter.VehicleId.Value}");
                    if (vehicleReportResponse.IsSuccessStatusCode)
                    {
                        var vehicleReportContent = await vehicleReportResponse.Content.ReadAsStringAsync();
                        var vehicleReport = JsonSerializer.Deserialize<VehicleCostReportDto>(vehicleReportContent, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                        reports.Add(vehicleReport);
                    }
                }

                // Load yearly report if year is selected
                if (filter.Year.HasValue)
                {
                    var yearlyReportResponse = await client.GetAsync($"api/maintenance/yearly-report/{filter.Year.Value}");
                    if (yearlyReportResponse.IsSuccessStatusCode)
                    {
                        var yearlyReportContent = await yearlyReportResponse.Content.ReadAsStringAsync();
                        var yearlyReport = JsonSerializer.Deserialize<YearlyCostReportDto>(yearlyReportContent, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                        reports.Add(yearlyReport);
                    }
                }

                ViewBag.Reports = reports ?? new List<object>();

                return View(filter);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading comparison report");
                TempData["ErrorMessage"] = "Rapor yüklenirken bir hata oluştu.";
                ViewBag.Vehicles = new List<VehicleDetailDto>();
                ViewBag.Years = Enumerable.Range(DateTime.Now.Year - 10, 11).ToList();
                ViewBag.Reports = new List<object>();
                return View(filter);
            }
        }

        // GET: Report/ExportReport
        public async Task<IActionResult> ExportReport(string reportType, int? vehicleId = null, int? year = null)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                string reportContent = string.Empty;
                string fileName = string.Empty;

                switch (reportType.ToLower())
                {
                    case "vehicle":
                        if (vehicleId.HasValue)
                        {
                            var vehicleReportResponse = await client.GetAsync($"api/maintenance/vehicle-report/{vehicleId.Value}");
                            if (vehicleReportResponse.IsSuccessStatusCode)
                            {
                                reportContent = await vehicleReportResponse.Content.ReadAsStringAsync();
                                fileName = $"vehicle_report_{vehicleId.Value}_{DateTime.Now:yyyyMMdd}.json";
                            }
                        }
                        break;

                    case "yearly":
                        if (year.HasValue)
                        {
                            var yearlyReportResponse = await client.GetAsync($"api/maintenance/yearly-report/{year.Value}");
                            if (yearlyReportResponse.IsSuccessStatusCode)
                            {
                                reportContent = await yearlyReportResponse.Content.ReadAsStringAsync();
                                fileName = $"yearly_report_{year.Value}_{DateTime.Now:yyyyMMdd}.json";
                            }
                        }
                        break;

                    default:
                        TempData["ErrorMessage"] = "Geçersiz rapor türü.";
                        return RedirectToAction(nameof(Index));
                }

                if (!string.IsNullOrEmpty(reportContent))
                {
                    var bytes = System.Text.Encoding.UTF8.GetBytes(reportContent);
                    return File(bytes, "application/json", fileName);
                }

                TempData["ErrorMessage"] = "Rapor oluşturulamadı.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting report");
                TempData["ErrorMessage"] = "Rapor dışa aktarılırken bir hata oluştu.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
