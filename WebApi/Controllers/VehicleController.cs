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

        [HttpGet("{id:int}")]
        public IActionResult GetVehicleById(int id)
        {
            try
            {
                var vehicle = _serviceManager.vehicleService.GetByIdWithDto(id);
                return Ok(new ApiResponse<VehicleDto>
                {
                    Success = true,
                    Message = "Araç başarıyla bulundu.",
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

        [HttpGet("test")]
        public IActionResult TestVehicles()
        {
            try
            {
                _logger.LogInformation("TestVehicles endpoint called");
                
                // Basit test verisi
                var testVehicles = new List<VehicleDetailDto>
                {
                    new VehicleDetailDto
                    {
                        Id = 1,
                        NumberPlate = "34ABC123",
                        DoorNo = "A1",
                        LineId = "L1",
                        TotalMaintenanceCost = 0,
                        TotalMaintenanceCount = 0,
                        LastMaintenanceDate = null
                    },
                    new VehicleDetailDto
                    {
                        Id = 2,
                        NumberPlate = "34DEF456",
                        DoorNo = "A2",
                        LineId = "L2",
                        TotalMaintenanceCost = 0,
                        TotalMaintenanceCount = 0,
                        LastMaintenanceDate = null
                    }
                };
                
                _logger.LogInformation($"Returning {testVehicles.Count} test vehicles");
                
                return Ok(new ApiResponse<List<VehicleDetailDto>>
                {
                    Success = true,
                    Message = "Test araçları başarıyla getirildi.",
                    Data = testVehicles
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in TestVehicles");
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Test araçları yüklenirken hata oluştu: {ex.Message}",
                    Data = null
                });
            }
        }

        [HttpPost("create-test-data")]
        public IActionResult CreateTestData()
        {
            try
            {
                _logger.LogInformation("CreateTestData endpoint called");
                
                // Test araçları oluştur
                var testVehicles = new List<Vehicle>
                {
                    new Vehicle { DoorNo = "A58", LineId = "L1", NumberPlate = "34AB34" },
                    new Vehicle { DoorNo = "A57", LineId = "L2", NumberPlate = "34EG57" },
                    new Vehicle { DoorNo = "A59", LineId = "L3", NumberPlate = "34CD89" }
                };
                
                foreach (var vehicle in testVehicles)
                {
                    _serviceManager.vehicleService.CreateWithDto(new VehicleDto
                    {
                        DoorNo = vehicle.DoorNo,
                        LineId = vehicle.LineId,
                        NumberPlate = vehicle.NumberPlate
                    });
                }
                
                _logger.LogInformation($"Created {testVehicles.Count} test vehicles");
                
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Test araçları başarıyla oluşturuldu.",
                    Data = null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateTestData");
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Test araçları oluşturulurken hata oluştu: {ex.Message}",
                    Data = null
                });
            }
        }
    }
}
