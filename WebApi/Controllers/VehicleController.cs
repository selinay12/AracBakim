using AracBakim.Business.Concrets;
using AracBakim.Business.Interfaces;
using AracBakim.Entities.DTOs;
using AracBakim.Entities.Entity;
using AracBakim.Entities.Wrapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Controllers
{
    [Route("[controller]")]
    [Route("api/[controller]")]
    [ApiController]
    public class VehicleController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        private readonly IServiceManager _serviceManager;
        private readonly ILogger<VehicleController> _logger;

        public VehicleController(IServiceManager serviceManager, ILogger<VehicleController> logger, ApplicationDbContext db )
        {
            _db=db;
            _serviceManager=serviceManager;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetAllVehicles()
        {
            try
            {
                var vehicles = _serviceManager.vehicleService.FindAllWithDto(false).ToList();
                return Ok(new ApiResponse<List<VehicleDto>>
                {
                    Success = true,
                    Message = "Araçlar başarıyla getirildi.",
                    Data = vehicles
                });
            }
            catch (Exception)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Araçlar yüklenirken hata oluştu.",
                    Data = null
                });
            }
        }

        [HttpGet("details")]
        public IActionResult GetAllVehiclesWithDetails()
        {
            try
            {
                _logger.LogInformation("GetAllVehiclesWithDetails metodu başladı");
                
                var vehicles = _serviceManager.vehicleService.FindAllWithDetails(false).ToList();
                
                _logger.LogInformation($"Found {vehicles.Count} vehicles with details");
                
                if (vehicles.Any())
                {
                    foreach (var vehicle in vehicles.Take(3))
                    {
                        _logger.LogInformation($"Vehicle: ID={vehicle.Id}, Plate={vehicle.NumberPlate}, Door={vehicle.DoorNo}, Line={vehicle.LineId}");
                    }
                }
                
                return Ok(new ApiResponse<List<VehicleDetailDto>>
                {
                    Success = true,
                    Message = "Araç detayları başarıyla getirildi.",
                    Data = vehicles
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAllVehiclesWithDetails");
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Araç detayları yüklenirken hata oluştu: {ex.Message}",
                    Data = null
                });
            }
        }

        // GET: api/Vehicle/5
        [HttpGet("{id}")]
        public async Task<ActionResult<VehicleDto>> GetVehicle(int id)
        {
            try
            {
                var vehicle = await _serviceManager.vehicleService.GetByIdAsync(id);
                if (vehicle == null)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Araç bulunamadı.",
                        Data = null
                    });
                }

                return Ok(new ApiResponse<Vehicle>
                {
                    Success = true,
                    Message = "Araç başarıyla getirildi.",
                    Data = vehicle
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting vehicle with id: {Id}", id);
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Araç getirilirken hata oluştu: {ex.Message}",
                    Data = null
                });
            }
        }

        [HttpGet("{id:int}/details")]
        public IActionResult GetVehicleByIdWithDetails(int id)
        {
            try
            {
                var vehicle = _serviceManager.vehicleService.GetByIdWithDetails(id);
                return Ok(new ApiResponse<VehicleDetailDto>
                {
                    Success = true,
                    Message = "Araç detayları başarıyla bulundu.",
                    Data = vehicle
                });
            }
            catch (ArgumentException)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Araç bulunamadı.",
                    Data = null
                });
            }
        }

        [HttpPost]
        public IActionResult CreateVehicle([FromBody] VehicleDto vehicleDto)
        {
            try
            {
                if (vehicleDto == null)
                { 
                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Araç verisi boş olamaz.",
                        Data = null
                    });
                }
                else
                {
                    _serviceManager.vehicleService.CreateWithDto(vehicleDto);
                    return StatusCode(201, new ApiResponse<VehicleDto>
                    {
                        Success = true,
                        Message = "Araç başarıyla oluşturuldu.",
                        Data = vehicleDto
                    });
                }
            }
            catch (Exception)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Araç oluşturulurken hata oluştu.",
                    Data = null
                });
            }
        }

        [HttpPut("{id:int}")]
        public IActionResult UpdateVehicle([FromRoute(Name ="id")]  int id, [FromBody]  UpdateVehicleRequest req )
        {
           
            if (req is null || req.Vehicle is null || req.User is null)
                return BadRequest(new ApiResponse<object> { Success=false, Message="Geçersiz istek.", Data=null });

            if (id != req.Vehicle.Id)
                return BadRequest(new ApiResponse<object> { Success=false, Message="URL'deki ID ile gönderilen veri ID'si eşleşmiyor.", Data=null });

            // Güvenlik: Body'den gelen AppUser'ı aynen kullanma; sadece Id'yi al ve DB'den çek
            var userFromDb = _db.Users.Find(req.User.Id); // ApplicationDbContext : IdentityDbContext<AppUser, ..., Guid>
            if (userFromDb is null)
                return Unauthorized(new ApiResponse<object> { Success=false, Message="Kullanıcı bulunamadı.", Data=null });

            try
            {
                _serviceManager.vehicleService.UpdateWithDto(req.Vehicle, userFromDb); // <-- AppUser'ı servise gönder
                return Ok(new ApiResponse<object> { Success=true, Message="Araç başarıyla güncellendi.", Data=null });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ApiResponse<object> { Success=false, Message=ex.Message, Data=null });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ApiResponse<object> { Success=false, Message=ex.Message, Data=null });
            }
            catch
            {
                return BadRequest(new ApiResponse<object> { Success=false, Message="Araç güncellenirken beklenmeyen bir hata oluştu.", Data=null });
            }

        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteVehicle([FromRoute(Name ="id")] int id,[FromBody] AppUser user)
        {
            //try
            //{
            //    var vehicleDto = _serviceManager.vehicleService.GetByIdWithDto(id);
            //    _serviceManager.vehicleService.DeleteWithDto(vehicleDto,user);

            //    return Ok(new ApiResponse<object>
            //    {
            //        Success = true,
            //        Message = "Araç başarıyla silindi.",
            //        Data = null
            //    });
            //}
            //catch (ArgumentException)
            //{
            //    return BadRequest(new ApiResponse<object>
            //    {
            //        Success = false,
            //        Message = "Araç silinirken hata oluştu.",
            //        Data = null
            //    });
            //}
            // 0) Basit doğrulama
            if (user is null || user.Id == Guid.Empty)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Geçersiz kullanıcı.",
                    Data = null
                });
            }

            try
            {
                // 1) Kullanıcıyı DB’den doğrula
                var userFromDb = _db.Users.Find(user.Id); // ApplicationDbContext: IdentityDbContext<AppUser, ..., Guid>
                if (userFromDb is null)
                {
                    return Unauthorized(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Kullanıcı bulunamadı.",
                        Data = null
                    });
                }

                // 2) Araç var mı kontrol et
                var vehicleDto = _serviceManager.vehicleService.GetByIdWithDto(id);
                if (vehicleDto == null)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Araç bulunamadı.",
                        Data = null
                    });
                }

                // 3) Sil
                _serviceManager.vehicleService.DeleteWithDto(vehicleDto, userFromDb);

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Araç başarıyla silindi.",
                    Data = null
                });
            }
            catch (InvalidOperationException ex)
            {
                // İş kuralı/bağımlılık çatışmaları (örn. bağlı kayıtlar) için 409
                return Conflict(new ApiResponse<object>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = null
                });
            }
            catch (ArgumentException ex)
            {
                // Geçersiz istek/veri
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = null
                });
            }
            catch (Exception)
            {
                // Beklenmeyen hata
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "Araç silinirken bir hata oluştu.",
                    Data = null
                });
            }

        }
    }
}
