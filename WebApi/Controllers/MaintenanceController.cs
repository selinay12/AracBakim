using AracBakim.Business.Concrets;
using AracBakim.Business.Interfaces;
using AracBakim.Entities.DTOs;
using AracBakim.Entities.Entity;
using AracBakim.Entities.Wrapper;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration.UserSecrets;
using System.Globalization;
using System.Security.Claims;
using System.Threading.Tasks;
using WebApi.Data;
using WebApi.Models;


namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaintenanceController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IServiceManager _serviceManager;
        private readonly IMapper _mapper;

        public MaintenanceController(IServiceManager servicemanager, IMapper mapper,ApplicationDbContext db)
        {
            _db=db;
            _serviceManager=servicemanager;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetAllMaintenance()
        {
            try
            {
                var maintenances = _serviceManager.maintenanceService.FindAllWithDto(false).ToList();
                return Ok(new ApiResponse<List<MaintenanceDto>>
                {
                    Success = true,
                    Message = "Bakım kayıtları başarıyla getirildi.",
                    Data = maintenances
                });
            }
            catch (Exception)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Bakım kayıtları yüklenirken hata oluştu.",
                    Data = null
                });
            }
        }

        [HttpGet("with-vehicle-details")]
        public IActionResult GetAllMaintenanceWithVehicleDetails()
        {
            try
            {
                var maintenances = _serviceManager.maintenanceService.FindAllWithVehicleDetails(false).ToList();

                return Ok(new ApiResponse<List<MaintenanceWithVehicleDto>>
                {
                    Success = true,
                    Message = "Bakım kayıtları araç detaylarıyla birlikte başarıyla getirildi.",
                    Data = maintenances
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Bakım kayıtları yüklenirken hata oluştu: {ex.Message}",
                    Data = null
                });
            }
        }

        [HttpGet("vehicle-report/{vehicleId:int}")]
        public async Task<IActionResult> GetVehicleReport(int vehicleId)
        {
            try
            {
             

                var maintenances = _serviceManager.maintenanceService.GetByVehicle(vehicleId, false).ToList();
               

                var vehicle = await _serviceManager.vehicleService.GetByIdAsync(vehicleId);

                if (maintenances.Any())
                {
                    var totalCost = maintenances.Sum(m => m.Cost);
                    var maintenanceCount = maintenances.Count;
                    var averageCost = maintenanceCount > 0 ? maintenances.Average(m => m.Cost) : 0;
                    var lastMaintenanceDate = maintenances.Max(m => m.DateTime);
                    var firstMaintenanceDate = maintenances.Min(m => m.DateTime);
                    var vehicleReport = new VehicleCostReportDto
                    {
                        VehicleId = vehicleId,
                        VehicleDoorNo = vehicle?.DoorNo ?? "",
                        VehicleNumberPlate = vehicle?.NumberPlate ?? "",
                        VehicleLineId = vehicle?.LineId ?? 0,
                        TotalMaintenanceCount = maintenanceCount,
                        TotalMaintenanceCost = totalCost,
                        TotalCost = totalCost,
                        MaintenanceCount = maintenanceCount,
                        AverageCost = averageCost,
                        LastMaintenanceDate = lastMaintenanceDate,
                        FirstMaintenanceDate = firstMaintenanceDate,
                        MonthlyCosts = Enumerable.Range(1, 12)
                            .Select(month =>
                            {
                                var monthMaintenances = maintenances.Where(m => m.DateTime.Month == month);
                                var count = monthMaintenances.Count();
                                var sum = monthMaintenances.Sum(m => m.Cost);
                                return new MonthlyCostDto
                                {
                                    Year = DateTime.Now.Year,
                                    Month = month,
                                    MonthName = CultureInfo.GetCultureInfo("tr-TR").DateTimeFormat.GetMonthName(month),
                                    Cost = sum,
                                    Count = count,
                                    MaintenanceCount = count,
                                    TotalCost = sum,
                                    AverageCost = count > 0 ? sum / count : 0
                                };
                            })
                            .OrderBy(m => m.Month)
                            .ToList()
                    };


                    return Ok(new ApiResponse<VehicleCostReportDto>
                    {
                        Success = true,
                        Message = "Araç raporu başarıyla getirildi.",
                        Data = vehicleReport
                    });
                }
                else
                {
                    // Bakım kaydı yoksa boş rapor döndür
                    var emptyReport = new VehicleCostReportDto
                    {
                        VehicleId = vehicleId,
                        VehicleDoorNo = vehicle?.DoorNo ?? "",
                        VehicleNumberPlate = vehicle?.NumberPlate ?? "",
                        VehicleLineId = vehicle?.LineId ?? 0,
                        TotalMaintenanceCount = 0,
                        TotalMaintenanceCost = 0,
                        TotalCost = 0,
                        MaintenanceCount = 0,
                        AverageCost = 0,
                        LastMaintenanceDate = null,
                        FirstMaintenanceDate = null,
                        MonthlyCosts = new List<MonthlyCostDto>()
                    };

                    Console.WriteLine($"No maintenance records found for vehicle {vehicleId}");

                    return Ok(new ApiResponse<VehicleCostReportDto>
                    {
                        Success = true,
                        Message = "Bu araç için bakım kaydı bulunamadı.",
                        Data = emptyReport
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting vehicle report for vehicle {vehicleId}: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");

                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Araç raporu yüklenirken hata oluştu: {ex.Message}",
                    Data = null
                });
            }
        }

        [HttpGet("summary")]
        public IActionResult GetMaintenanceSummary()
        {
            try
            {
                var maintenances = _serviceManager.maintenanceService.FindAllWithDto(false).ToList();

                var summary = new MaintenanceSummary
                {
                    TotalMaintenances = maintenances.Count,
                    TotalCost = maintenances.Sum(m => m.Cost),
                    ThisMonthMaintenances = maintenances.Count(m => m.DateTime.Month == DateTime.Now.Month && m.DateTime.Year == DateTime.Now.Year),
                    PendingMaintenances = 0
                };

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Özet bilgileri başarıyla getirildi.",
                    Data = summary
                });
            }
            catch (Exception)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Özet bilgileri yüklenirken hata oluştu.",
                    Data = null
                });
            }
        }

        [HttpGet("yearly-report/{year:int}")]
        public IActionResult GetYearlyReport(int year)
        {
            
            try
            {
                var maintenances = _serviceManager.maintenanceService.FindAllWithDto(false).ToList();
                var yearlyMaintenances = maintenances.Where(m => m.DateTime.Year == year).ToList();
                var vehicles = _serviceManager.vehicleService.FindAllWithDto(false).ToList();
                var vmap = vehicles.ToDictionary(v => v.Id, v => v);

                var yearlyReport = new YearlyCostReportDto
                {
                    Year = year,
                    TotalCost = yearlyMaintenances.Sum(m => m.Cost),
                    TotalCount = yearlyMaintenances.Count,
                    TotalMaintenanceCount = yearlyMaintenances.Count,
                    VehicleCount = yearlyMaintenances.Select(m => m.VehicleId).Distinct().Count(),

                    MonthlyCosts = Enumerable.Range(1, 12)
                        .Select(mnth =>
                        {
                            var g = yearlyMaintenances.Where(x => x.DateTime.Month == mnth);
                            var count = g.Count();
                            var sum = g.Sum(x => x.Cost);
                            return new MonthlyCostDto
                            {
                                Year = year,
                                Month = mnth,
                                MonthName = CultureInfo.GetCultureInfo("tr-TR").DateTimeFormat.GetMonthName(mnth),
                                Count = count,
                                Cost = sum,
                                MaintenanceCount = count,
                                TotalCost = sum,
                                AverageCost = count > 0 ? sum / count : 0
                            };
                        })
                        .OrderBy(x => x.Month)
                        .ToList(),
                  
                    VehicleCosts = yearlyMaintenances
                        .GroupBy(m => m.VehicleId)
                        .Select(g =>
                        {
                            vmap.TryGetValue(g.Key, out var v);
                            return new VehicleCostSummaryDto
                            {
                                VehicleId = g.Key,
                                VehicleDoorNo = v?.DoorNo ?? string.Empty,
                                VehicleNumberPlate = v?.NumberPlate ?? string.Empty,
                                MaintenanceCount = g.Count(),
                                TotalCount = g.Count(),
                                TotalCost = g.Sum(m => m.Cost),
                                AverageCost = g.Count() > 0 ? g.Average(m => m.Cost) : 0
                            };
                        })
                        .OrderByDescending(v => v.TotalCost)
                        .ToList()
                };

                yearlyReport.VehicleBreakdown = yearlyReport.VehicleCosts;

                return Ok(new ApiResponse<YearlyCostReportDto>
                {
                    Success = true,
                    Message = "Yıllık rapor başarıyla getirildi.",
                    Data = yearlyReport
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Yıllık rapor yüklenirken hata oluştu: {ex.Message}",
                    Data = null
                });
            }


        }

        [HttpGet("{id:int}")]
        public IActionResult GetMaintenanceById(int id)
        {
            try
            {
                var maintenance = _serviceManager.maintenanceService.GetByIdWithDto(id);
                return Ok(new ApiResponse<MaintenanceDto>
                {
                    Success = true,
                    Message = "Bakım kaydı başarıyla bulundu.",
                    Data = maintenance
                });
            }
            catch (ArgumentException)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Bakım kaydı bulunamadı.",
                    Data = null
                });
            }
        }

        [HttpPost]
        [Route("")]
        public IActionResult CreateMaintenance([FromBody] MaintenanceCreateDto maintenanceCreateDto)
        {
            try
            {
                if (maintenanceCreateDto == null)
                {
                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Bakım kaydı verisi boş olamaz.",
                        Data = null
                    });
                }

                var vehicle = _serviceManager.vehicleService.GetByIdWithDto(maintenanceCreateDto.VehicleId);
                if (vehicle == null)
                {
                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Seçilen araç bulunamadı.",
                        Data = null
                    });
                }

                var maintenanceDto = new MaintenanceDto
                {
                    DateTime = maintenanceCreateDto.DateTime,
                    Description = maintenanceCreateDto.Description,
                    Cost = maintenanceCreateDto.Cost,
                    VehicleId = maintenanceCreateDto.VehicleId
                };

                _serviceManager.maintenanceService.CreateWithDto(maintenanceDto);

                var createdMaintenance = _serviceManager.maintenanceService.FindAllWithDto(false)
                    .OrderByDescending(m => m.Id)
                    .FirstOrDefault(m => m.VehicleId == maintenanceCreateDto.VehicleId
                                    && m.DateTime == maintenanceCreateDto.DateTime
                                    && m.Cost == maintenanceCreateDto.Cost);

                return StatusCode(201, new ApiResponse<MaintenanceDto>
                {
                    Success = true,
                    Message = "Bakım kaydı başarıyla oluşturuldu.",
                    Data = createdMaintenance ?? new MaintenanceDto
                    {
                        DateTime = maintenanceCreateDto.DateTime,
                        Description = maintenanceCreateDto.Description,
                        Cost = maintenanceCreateDto.Cost,
                        VehicleId = maintenanceCreateDto.VehicleId
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating maintenance: {ex.Message}");
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Bakım kaydı oluşturulurken hata oluştu: {ex.Message}",
                    Data = null
                });
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateMaintenance([FromRoute(Name = "id")] int id, [FromBody] UpdateMaintenanceRequest req)
        {
            //if (id != maintenanceUpdateDto.Id)
            //{
            //    return BadRequest(new ApiResponse<object>
            //    {
            //        Success = false,
            //        Message = "URL'deki ID ile gönderilen veri ID'si eşleşmiyor.",
            //        Data = null
            //    });
            //}

            //try
            //{
            //    // 1) Claims’ten Guid userId al
            //    var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            //    if (!Guid.TryParse(userIdStr, out var userId))
            //        return Unauthorized(new ApiResponse<object> { Success=false, Message="Kullanıcı kimliği bulunamadı.", Data=null });

            //    // 2) AppUser’ı DB’den getir
            //    var user = await _db.Users.FindAsync(userId);            // <-- SORUDAKİ SATIRIN SENDeki KARŞILIĞI
            //    if (user is null)
            //        return Unauthorized(new ApiResponse<object> { Success=false, Message="Kullanıcı bulunamadı.", Data=null });
            //    var maintenanceDto = new MaintenanceDto
            //    {
            //        Id = maintenanceUpdateDto.Id,
            //        DateTime = maintenanceUpdateDto.DateTime,
            //        Description = maintenanceUpdateDto.Description,
            //        Cost = maintenanceUpdateDto.Cost,
            //        VehicleId = maintenanceUpdateDto.VehicleId
            //    };

            //    _serviceManager.maintenanceService.UpdateWithDto(maintenanceDto,user);
            //    return Ok(new ApiResponse<object>
            //    {
            //        Success = true,
            //        Message = "Bakım kaydı başarıyla güncellendi.",
            //        Data = null
            //    });
            //}
            //catch (Exception)
            //{
            //    return BadRequest(new ApiResponse<object>
            //    {
            //        Success = false,
            //        Message = "Bakım kaydı güncellenirken hata oluştu.",
            //        Data = null
            //    });
            //}
            if (req is null || req.Maintenance is null || req.User is null)
                return BadRequest(new ApiResponse<object> { Success = false, Message = "Geçersiz veri.", Data = null });

            if (id != req.Maintenance.Id)
                return BadRequest(new ApiResponse<object> { Success = false, Message = "URL'deki ID ile gönderilen veri ID'si eşleşmiyor.", Data = null });

            try
            {
                // Body'den gelen AppUser'ı olduğu gibi kullanma — sadece Id ile DB’den doğrula
                var userFromDb = await _db.Users.FindAsync(req.User.Id);
                if (userFromDb is null)
                    return Unauthorized(new ApiResponse<object> { Success = false, Message = "Kullanıcı bulunamadı.", Data = null });

                // Dilersen Exists kontrolü ekleyebilirsin:
                // if (!_serviceManager.maintenanceService.Exists(id)) return NotFound(...);

                var maintenanceDto = new MaintenanceDto
                {
                    Id          = req.Maintenance.Id,
                    DateTime    = req.Maintenance.DateTime,
                    Description = req.Maintenance.Description,
                    Cost        = req.Maintenance.Cost,
                    VehicleId   = req.Maintenance.VehicleId
                };

                _serviceManager.maintenanceService.UpdateWithDto(maintenanceDto, userFromDb);

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Bakım kaydı başarıyla güncellendi.",
                    Data = null
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ApiResponse<object> { Success = false, Message = ex.Message, Data = null });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new ApiResponse<object> { Success = false, Message = ex.Message, Data = null });
            }
            catch (Exception)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Bakım kaydı güncellenirken hata oluştu.",
                    Data = null
                });
            }

        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteMaintenance([FromRoute(Name = "id")] int id,[FromBody] AppUser user)
        {
            //try
            //{
            //    var maintenanceDto = _serviceManager.maintenanceService.GetByIdWithDto(id);

            //    _serviceManager.maintenanceService.DeleteWithDto(maintenanceDto,user);

            //    return Ok(new ApiResponse<object>
            //    {
            //        Success = true,
            //        Message = "Bakım kaydı başarıyla silindi.",
            //        Data = null
            //    });
            //}
            //catch (ArgumentException ex)
            //{
            //    return BadRequest(new ApiResponse<object>
            //    {
            //        Success = false,
            //        Message = ex.Message,
            //        Data = null
            //    });
            //}
            //catch (InvalidOperationException ex)
            //{
            //    return BadRequest(new ApiResponse<object>
            //    {
            //        Success = false,
            //        Message = ex.Message,
            //        Data = null
            //    });
            //}
            //catch (Exception)
            //{
            //    return BadRequest(new ApiResponse<object>
            //    {
            //        Success = false,
            //        Message = "Bakım kaydı silinirken hata oluştu.",
            //        Data = null
            //    });
            //}
            if (user is null || user.Id == Guid.Empty)
                return BadRequest(new ApiResponse<object> { Success = false, Message = "Geçersiz kullanıcı.", Data = null });

            try
            {
                // AppUser’ı DB’den doğrula
                var userFromDb = _db.Users.Find(user.Id);
                if (userFromDb is null)
                    return Unauthorized(new ApiResponse<object> { Success = false, Message = "Kullanıcı bulunamadı.", Data = null });

                // Kayıt var mı (opsiyonel):
                // if (!_serviceManager.maintenanceService.Exists(id)) return NotFound(...);

                var maintenanceDto = _serviceManager.maintenanceService.GetByIdWithDto(id);
                if (maintenanceDto == null)
                    return NotFound(new ApiResponse<object> { Success = false, Message = "Bakım kaydı bulunamadı.", Data = null });

                _serviceManager.maintenanceService.DeleteWithDto(maintenanceDto, userFromDb);

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Bakım kaydı başarıyla silindi.",
                    Data = null
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ApiResponse<object> { Success = false, Message = ex.Message, Data = null });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new ApiResponse<object> { Success = false, Message = ex.Message, Data = null });
            }
            catch (Exception)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Bakım kaydı silinirken hata oluştu.",
                    Data = null
                });
            }

        }

        [HttpGet("vehicle/{vehicleId:int}")]
        public IActionResult GetMaintenancesByVehicle([FromRoute(Name = "vehicleId")] int vehicleId)
        {
            try
            {
                var maintenances = _serviceManager.maintenanceService.FindAllWithDto(false)
                    .Where(m => m.VehicleId == vehicleId)
                    .ToList();
                return Ok(new ApiResponse<List<MaintenanceDto>>
                {
                    Success = true,
                    Message = "Araç bakım kayıtları başarıyla getirildi.",
                    Data = maintenances
                });
            }
            catch (Exception)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Araç bakım kayıtları getirilirken hata oluştu.",
                    Data = null
                });
            }
        }

        [HttpGet("daterange")]
        public IActionResult GetMaintenancesByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            try
            {
                var maintenances = _serviceManager.maintenanceService.FindAllWithDto(false)
                    .Where(m => m.DateTime.Date >= startDate.Date && m.DateTime.Date <= endDate.Date)
                    .ToList();
                return Ok(new ApiResponse<List<MaintenanceDto>>
                {
                    Success = true,
                    Message = "Tarih aralığı bakım kayıtları başarıyla getirildi.",
                    Data = maintenances
                });
            }
            catch (Exception)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Tarih aralığı bakım kayıtları getirilirken hata oluştu.",
                    Data = null
                });
            }
        }

        [HttpGet("totalcost/vehicle/{vehicleId:int}")]
        public IActionResult GetTotalCostByVehicle([FromRoute(Name = "vehicleId")] int vehicleId)
        {
            try
            {
                var totalCost = _serviceManager.maintenanceService.GetTotalCostByVehicle(vehicleId);
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = $"Araç ID {vehicleId} için toplam maliyet başarıyla hesaplandı.",
                    Data = new
                    {
                        VehicleId = vehicleId,
                        TotalCost = totalCost
                    }
                });
            }
            catch (Exception)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Toplam maliyet hesaplanırken hata oluştu.",
                    Data = null
                });
            }
        }

        [HttpGet("totalcost/vehicle/{vehicleId:int}/year/{year:int}")]
        public IActionResult GetTotalCostByVehicleAndYear([FromRoute(Name = "vehicleId")] int vehicleId, [FromRoute(Name = "year")] int year)
        {
            try
            {
                var totalCost = _serviceManager.maintenanceService.GetTotalCostByVehicleAndYear(vehicleId, year);
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = $"Araç ID {vehicleId} için {year} yılı toplam maliyeti başarıyla hesaplandı.",
                    Data = new
                    {
                        VehicleId = vehicleId,
                        Year = year,
                        TotalCost = totalCost
                    }
                });
            }
            catch (Exception)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Yıllık maliyet hesaplanırken hata oluştu.",
                    Data = null
                });
            }
        }

        [HttpGet("yearlycosts")]
        public IActionResult GetYearlyCosts()
        {
            try
            {
                var yearlyCosts = _serviceManager.maintenanceService.GetYearlyCosts();
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Yıllık maliyetler başarıyla getirildi.",
                    Data = yearlyCosts
                });
            }
            catch (Exception)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Yıllık maliyetler getirilirken hata oluştu.",
                    Data = null
                });
            }
        }



        [HttpGet("vehiclecostreport")]
        public IActionResult GetVehicleCostReport([FromQuery] int? vehicleId = null, [FromQuery] int? year = null)
        {
            try
            {
                var allMaintenances = _serviceManager.maintenanceService.FindAllWithDto(false).ToList();
                var allVehicles = _serviceManager.vehicleService.FindAllWithDto(false).ToList();

                var selectedYear = year ?? DateTime.Now.Year;
                var selectedVehicleId = vehicleId;

                var monthlyCosts = new List<object>();
                for (int month = 1; month <= 12; month++)
                {
                    var monthMaintenances = allMaintenances.Where(m =>
                        m.DateTime.Month == month &&
                        m.DateTime.Year == selectedYear &&
                        (!selectedVehicleId.HasValue || m.VehicleId == selectedVehicleId.Value)).ToList();

                    var monthCost = monthMaintenances.Sum(m => m.Cost);
                    var monthCount = monthMaintenances.Count;

                    monthlyCosts.Add(new
                    {
                        Month = month,
                        MonthName = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(month),
                        Cost = monthCost,
                        MaintenanceCount = monthCount
                    });
                }

                var totalCost = monthlyCosts.Sum(m => (decimal)((dynamic)m).Cost);
                var totalCount = monthlyCosts.Sum(m => (int)((dynamic)m).MaintenanceCount);

                var report = new
                {
                    VehicleId = selectedVehicleId,
                    VehicleInfo = selectedVehicleId.HasValue ?
                        allVehicles.FirstOrDefault(v => v.Id == selectedVehicleId.Value)?.DisplayName : "Tüm Araçlar",
                    MonthlyCosts = monthlyCosts,
                    TotalCost = totalCost,
                    TotalMaintenanceCount = totalCount
                };

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Araç maliyet raporu başarıyla oluşturuldu.",
                    Data = report
                });
            }
            catch (Exception)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Araç maliyet raporu oluşturulurken hata oluştu.",
                    Data = null
                });
            }
        }

        [HttpGet("yearlycostreport")]
        public IActionResult GetYearlyCostReport([FromQuery] int? year = null)
        {
            try
            {
                var allMaintenances = _serviceManager.maintenanceService.FindAllWithDto(false).ToList();
                var allVehicles = _serviceManager.vehicleService.FindAllWithDto(false).ToList();

                var selectedYear = year ?? DateTime.Now.Year;

                var vehicleCosts = allVehicles.Select(vehicle => new
                {
                    VehicleId = vehicle.Id,
                    VehicleInfo = vehicle.DisplayName,
                    TotalCost = allMaintenances.Where(m => m.VehicleId == vehicle.Id && m.DateTime.Year == selectedYear).Sum(m => m.Cost),
                    MaintenanceCount = allMaintenances.Count(m => m.VehicleId == vehicle.Id && m.DateTime.Year == selectedYear)
                }).ToList();

                var totalYearlyCost = vehicleCosts.Sum(v => v.TotalCost);
                var totalMaintenanceCount = vehicleCosts.Sum(v => v.MaintenanceCount);

                var report = new
                {
                    Year = selectedYear,
                    VehicleCosts = vehicleCosts,
                    TotalYearlyCost = totalYearlyCost,
                    TotalMaintenanceCount = totalMaintenanceCount
                };

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Yıllık maliyet raporu başarıyla oluşturuldu.",
                    Data = report
                });
            }
            catch (Exception)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Yıllık maliyet raporu oluşturulurken hata oluştu.",
                    Data = null
                });
            }
        }

        [HttpGet("history")]
        public IActionResult GetMaintenanceHistory([FromQuery] int? vehicleId = null, [FromQuery] DateTime? startDate = null, [FromQuery] DateTime? endDate = null)
        {
            try
            {
                var allMaintenances = _serviceManager.maintenanceService.FindAllWithDto(false).ToList();

                var filteredMaintenances = allMaintenances.AsQueryable();

                if (vehicleId.HasValue)
                {
                    filteredMaintenances = filteredMaintenances.Where(m => m.VehicleId == vehicleId.Value);
                }

                if (startDate.HasValue)
                {
                    filteredMaintenances = filteredMaintenances.Where(m => m.DateTime.Date >= startDate.Value.Date);
                }

                if (endDate.HasValue)
                {
                    filteredMaintenances = filteredMaintenances.Where(m => m.DateTime.Date <= endDate.Value.Date);
                }

                var history = filteredMaintenances.OrderByDescending(m => m.DateTime).ToList();

                return Ok(new ApiResponse<List<MaintenanceDto>>
                {
                    Success = true,
                    Message = "Bakım geçmişi başarıyla getirildi.",
                    Data = history
                });
            }
            catch (Exception)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Bakım geçmişi getirilirken hata oluştu.",
                    Data = null
                });
            }
        }


        public class MaintenanceSummary
        {
            public int TotalMaintenances { get; set; }
            public decimal TotalCost { get; set; }
            public int ThisMonthMaintenances { get; set; }
            public int PendingMaintenances { get; set; }
        }
    }
}

