using AracBakim.Business.Concrets;
using AracBakim.Business.Interfaces;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using AracBakim.Entities.DTOs;
using Microsoft.Extensions.Logging;

using AracBakim.Entities.Entity;
using System.Threading.Tasks;

namespace WebApi.Controllers
{
    [Route("[controller]")]
    [Route("api/[controller]")]
    [ApiController]
    public class VehicleController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;
        private readonly ILogger<VehicleController> _logger;

        public VehicleController(IServiceManager serviceManager, ILogger<VehicleController> logger)
        {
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

                return Ok(new ApiResponse<VehicleDto>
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
        public IActionResult UpdateVehicle([FromRoute(Name ="id")]  int id, [FromBody] VehicleDto vehicleDto)
        {
                        if (id != vehicleDto.Id)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                        Message = "URL'deki ID ile gönderilen veri ID'si eşleşmiyor.",
                        Data = null
                });
            }

            try
            {
                _serviceManager.vehicleService.UpdateWithDto(vehicleDto);
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Araç başarıyla güncellendi.",
                    Data = null
                });
            }
            catch (Exception)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Araç güncellenirken hata oluştu.",
                    Data = null
                });
            }
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteVehicle([FromRoute(Name ="id")] int id)
        {
            try
            {
                var vehicleDto = _serviceManager.vehicleService.GetByIdWithDto(id);
                _serviceManager.vehicleService.DeleteWithDto(vehicleDto);

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Araç başarıyla silindi.",
                    Data = null
                });
            }
            catch (ArgumentException)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Araç silinirken hata oluştu.",
                    Data = null
                });
            }
        }
    }
}
