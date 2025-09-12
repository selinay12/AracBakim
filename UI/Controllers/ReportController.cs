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

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> VehicleReport(int? vehicleId = null)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");

                var vehiclesResponse = await client.GetAsync("api/vehicle/details");
                var vehicles = new List<VehicleDetailDto>();
                if (vehiclesResponse.IsSuccessStatusCode)
                {
                    var vehiclesContent = await vehiclesResponse.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<VehicleDetailDto>>>(vehiclesContent,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    vehicles = apiResponse?.Success == true && apiResponse.Data != null ? apiResponse.Data : new List<VehicleDetailDto>();
                }
                ViewBag.Vehicles = vehicles;

                if (vehicleId.HasValue)
                {
                    var reportResponse = await client.GetAsync($"api/maintenance/vehicle-report/{vehicleId.Value}");
                    if (reportResponse.IsSuccessStatusCode)
                    {
                        var reportContent = await reportResponse.Content.ReadAsStringAsync();
                        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                        var apiReport = JsonSerializer.Deserialize<ApiResponse<VehicleCostReportDto>>(reportContent, options);

                        ViewBag.VehicleReport = (apiReport?.Success == true) ? apiReport.Data : null;

                        if (apiReport?.Success != true)
                            TempData["ErrorMessage"] = apiReport?.Message ?? "Araç raporu yüklenemedi.";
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


        [HttpPost]
        public async Task<IActionResult> VehicleReport(ReportFilterDto filter)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");

                var vehiclesResponse = await client.GetAsync("api/vehicle/details");
                var vehicles = new List<VehicleDetailDto>();
                if (vehiclesResponse.IsSuccessStatusCode)
                {
                    var vehiclesContent = await vehiclesResponse.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<VehicleDetailDto>>>(vehiclesContent,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    vehicles = apiResponse?.Success == true && apiResponse.Data != null ? apiResponse.Data : new List<VehicleDetailDto>();
                }
                ViewBag.Vehicles = vehicles;

                if (filter.VehicleId.HasValue)
                {
                    var reportResponse = await client.GetAsync($"api/maintenance/vehicle-report/{filter.VehicleId.Value}");
                    if (reportResponse.IsSuccessStatusCode)
                    {
                        var reportContent = await reportResponse.Content.ReadAsStringAsync();

                        var apiReport = JsonSerializer.Deserialize<ApiResponse<VehicleCostReportDto>>(reportContent,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                        ViewBag.VehicleReport = apiReport?.Data;

                        if (apiReport?.Success != true)
                            TempData["ErrorMessage"] = apiReport?.Message ?? "Araç raporu yüklenemedi.";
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

        public async Task<IActionResult> YearlyReport(int? year = null)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");

                if (!year.HasValue)
                {
                    year = DateTime.Now.Year;
                }

                ViewBag.SelectedYear = year.Value;
                ViewBag.Years = Enumerable.Range(DateTime.Now.Year - 10, 11).ToList();

                var reportResponse = await client.GetAsync($"api/maintenance/yearly-report/{year.Value}");
                if (reportResponse.IsSuccessStatusCode)
                {
                    var reportContent = await reportResponse.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<ApiResponse<YearlyCostReportDto>>(reportContent,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (apiResponse?.Success == true && apiResponse.Data != null)
                    {
                        ViewBag.YearlyReport = apiResponse.Data;
                    }
                }
                else
                {
                    TempData["ErrorMessage"] = $"API hata kodu: {reportResponse.StatusCode}";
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
        [HttpPost]
        public async Task<IActionResult> YearlyReport(ReportFilterDto filter)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");

                if (!filter.Year.HasValue)
                {
                    filter.Year = DateTime.Now.Year;
                }

                ViewBag.SelectedYear = filter.Year.Value;
                ViewBag.Years = Enumerable.Range(DateTime.Now.Year - 10, 11).ToList();

                var reportResponse = await client.GetAsync($"api/maintenance/yearly-report/{filter.Year.Value}");
                if (reportResponse.IsSuccessStatusCode)
                {
                    var reportContent = await reportResponse.Content.ReadAsStringAsync();
                    var apiResponse = JsonSerializer.Deserialize<ApiResponse<YearlyCostReportDto>>(reportContent,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (apiResponse?.Success == true && apiResponse.Data != null)
                    {
                        ViewBag.YearlyReport = apiResponse.Data;
                    }
                }
                else
                {
                    TempData["ErrorMessage"] = $"API hata kodu: {reportResponse.StatusCode}";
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

        // GET: Report/GetMonthlyChartData
        [HttpGet]
        public async Task<IActionResult> GetMonthlyChartData(int? vehicleId = null, int? year = null)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                var monthLabels = new[] { "Ocak", "Şubat", "Mart", "Nisan", "Mayıs", "Haziran", 
                                        "Temmuz", "Ağustos", "Eylül", "Ekim", "Kasım", "Aralık" };
                
                var chartData = new
                {
                    labels = monthLabels,
                    data = new decimal[12],
                    maintenanceCounts = new int[12]
                };

                if (vehicleId.HasValue)
                {
                    chartData = (dynamic)await GetVehicleMonthlyData(client, vehicleId.Value, monthLabels);
                }
                else if (year.HasValue)
                {
                    chartData = (dynamic)await GetYearlyMonthlyData(client, year.Value, monthLabels);
                }

                return Json(chartData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading monthly chart data");
                return Json(new { error = "Veri yüklenirken bir hata oluştu." });
            }
        }

        private async Task<object> GetVehicleMonthlyData(HttpClient client, int vehicleId, string[] monthLabels)
        {
            var reportResponse = await client.GetAsync($"api/maintenance/vehicle-report/{vehicleId}");
            if (!reportResponse.IsSuccessStatusCode) return GetEmptyChartData(monthLabels);

            var reportContent = await reportResponse.Content.ReadAsStringAsync();
            var apiReport = JsonSerializer.Deserialize<ApiResponse<VehicleCostReportDto>>(reportContent,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return ProcessMonthlyData(apiReport?.Data?.MonthlyCosts, monthLabels);
        }

        private async Task<object> GetYearlyMonthlyData(HttpClient client, int year, string[] monthLabels)
        {
            var reportResponse = await client.GetAsync($"api/maintenance/yearly-report/{year}");
            if (!reportResponse.IsSuccessStatusCode) return GetEmptyChartData(monthLabels);

            var reportContent = await reportResponse.Content.ReadAsStringAsync();
            var apiReport = JsonSerializer.Deserialize<ApiResponse<YearlyCostReportDto>>(reportContent,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return ProcessMonthlyData(apiReport?.Data?.MonthlyCosts, monthLabels);
        }

        private object ProcessMonthlyData(IEnumerable<dynamic>? monthlyCosts, string[] monthLabels)
        {
            if (monthlyCosts == null) return GetEmptyChartData(monthLabels);

            var monthlyData = new decimal[12];
            var maintenanceCounts = new int[12];

            foreach (var monthlyCost in monthlyCosts)
            {
                if (monthlyCost.Month >= 1 && monthlyCost.Month <= 12)
                {
                    monthlyData[monthlyCost.Month - 1] = monthlyCost.TotalCost;
                    maintenanceCounts[monthlyCost.Month - 1] = monthlyCost.MaintenanceCount;
                }
            }

            return new
            {
                labels = monthLabels,
                data = monthlyData,
                maintenanceCounts = maintenanceCounts
            };
        }

        private object GetEmptyChartData(string[] monthLabels)
        {
            return new
            {
                labels = monthLabels,
                data = new decimal[12],
                maintenanceCounts = new int[12]
            };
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
