using AracBakim.Business.Interfaces;
using AracBakim.DataAccess.Interfaces;
using AracBakim.Entities.DTOs;
using AracBakim.Entities.Entity;
using AutoMapper;
using Microsoft.Extensions.Logging;

namespace AracBakim.Business.Concrets
{
    public class LineManager : ILineService
    {
        private readonly IRepositoryManager _manager;
        private readonly IMapper _mapper;
        private readonly IloggerService _logger;


        public LineManager(IRepositoryManager manager, IMapper mapper,IloggerService logger)
        {
            _manager = manager;
            _mapper = mapper;
            _logger=logger;
        }

        public IQueryable<LineDto> FindAll(bool trackChanges)
        {
            try
            {
                
                var lines = _manager.LineRepository.FindAll(trackChanges);
                var result = lines.Select(line => new LineDto
                {
                    Id = line.Id,
                    LineId = line.LineId,
                    VehicleCount = line.Vehicles != null ? line.Vehicles.Count : 0,
                    TotalMaintenanceCost = line.Vehicles != null ? line.Vehicles.SelectMany(v => v.MaintenanceRecords).Sum(m => m.Cost) : 0,
                    TotalMaintenanceCount = line.Vehicles != null ? line.Vehicles.SelectMany(v => v.MaintenanceRecords).Count() : 0
                });

                return result.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Hatlar listelenirken bir hata oluştu.", ex);
            }
        }

        public LineDto? FindById(int id, bool trackChanges)
        {
            try
            {
                
                var line = _manager.LineRepository.FindByCondition(l => l.Id == id, trackChanges).FirstOrDefault();
                
                if (line == null)
                {
                    return null;
                }

                return new LineDto
                {
                    Id = line.Id,
                    LineId = line.LineId,
                    VehicleCount = line.Vehicles != null ? line.Vehicles.Count : 0,
                    TotalMaintenanceCost = line.Vehicles != null ? line.Vehicles.SelectMany(v => v.MaintenanceRecords).Sum(m => m.Cost) : 0,
                    TotalMaintenanceCount = line.Vehicles != null ? line.Vehicles.SelectMany(v => v.MaintenanceRecords).Count() : 0
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Hat alınırken bir hata oluştu.", ex);
            }
        }

        public LineDto Create(LineCreateDto lineCreateDto)
        {
            try
            {

                var line = _mapper.Map<Line>(lineCreateDto);
                _manager.LineRepository.Create(line);
                _manager.Save();


                return new LineDto
                {
                    Id = line.Id,
                    LineId = line.LineId,
                    VehicleCount = 0,
                    TotalMaintenanceCost = 0,
                    TotalMaintenanceCount = 0
                };
            }

            catch (Microsoft.EntityFrameworkCore.DbUpdateException ex)
            {
                
                if (ex.InnerException?.Message.Contains("duplicate key") == true || 
                    ex.InnerException?.Message.Contains("unique constraint") == true)
                {
                    throw new InvalidOperationException($"Bu hat ID'si zaten mevcut: {lineCreateDto.LineId}");
                }
                
                throw new InvalidOperationException($"Veritabanı hatası: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex) when (!(ex is InvalidOperationException))
            {
                throw new InvalidOperationException($"Hat oluşturulurken bir hata oluştu: {ex.Message}", ex);
            }
        }

        public void Update(LineUpdateDto lineUpdateDto,AppUser user)
        {
            try
            {

                var line = _manager.LineRepository.FindByCondition(l => l.Id == lineUpdateDto.Id, true).FirstOrDefault();
                
                if (line == null)
                {
                    throw new InvalidOperationException($"ID: {lineUpdateDto.Id} olan hat bulunamadı");
                }

                var existingLine = _manager.LineRepository.FindByCondition(l => l.LineId == lineUpdateDto.LineId && l.Id != lineUpdateDto.Id, false).FirstOrDefault();
                if (existingLine != null)
                {
                    throw new InvalidOperationException($"Bu hat ID'si zaten mevcut: {lineUpdateDto.LineId}");
                }
                var oldValues = new { line.Id, line.LineId };

                line.LineId = lineUpdateDto.LineId;
                _manager.Save();
                _logger.LogUpdate(oldValues, new { line.Id, line.LineId },user);


            }
            catch (Exception ex) when (!(ex is InvalidOperationException))
            {
                _logger.LogError("Hat güncellenirken bir hata oluştu.", ex);

                throw new InvalidOperationException("Hat güncellenirken bir hata oluştu.", ex);
            }
        }

        public void Delete(int id,AppUser user)
        {
            try
            {

                var line = _manager.LineRepository.FindByCondition(l => l.Id == id, true).FirstOrDefault();
                
                if (line == null)
                {
                    throw new InvalidOperationException($"ID: {id} olan hat bulunamadı");
                }

                if (line.Vehicles != null && line.Vehicles.Any())
                {
                    throw new InvalidOperationException($"Bu hatta ait araçlar bulunduğu için silinemez. Önce araçları başka bir hata taşıyın.");
                }

                var oldValues = new { line.Id, line.LineId };

                _manager.LineRepository.Delete(line);
                _manager.Save();
                _logger.LogDelete(oldValues,user);


            }
            catch (Exception ex) when (!(ex is InvalidOperationException))
            {
                _logger.LogError("Hat silinirken bir hata oluştu.", ex);

                throw new InvalidOperationException("Hat silinirken bir hata oluştu.", ex);
            }
        }

        public bool Exists(int id)
        {
            return _manager.LineRepository.FindByCondition(l => l.Id == id, false).Any();
        }

        public bool ExistsByLineId(string lineId)
        {
            return _manager.LineRepository.FindByCondition(l => l.LineId == lineId, false).Any();
        }

        public IQueryable<LineWithVehiclesDto> FindAllWithVehicles(bool trackChanges)
        {
            try
            {
                
                var lines = _manager.LineRepository.FindAll(trackChanges);
                var result = lines.Select(line => new LineWithVehiclesDto
                {
                    Id = line.Id,
                    LineId = line.LineId,
                    Vehicles = line.Vehicles != null ? line.Vehicles.Select(v => new VehicleDto
                    {
                        Id = v.Id,
                        DoorNo = v.DoorNo,
                        LineId = v.LineId,
                        NumberPlate = v.NumberPlate,
                        TotalMaintenanceCost = v.MaintenanceRecords != null ? v.MaintenanceRecords.Sum(m => m.Cost) : 0,
                        TotalMaintenanceCount = v.MaintenanceRecords != null ? v.MaintenanceRecords.Count : 0,
                        LastMaintenanceDate = v.MaintenanceRecords != null && v.MaintenanceRecords.Any() ? v.MaintenanceRecords.OrderByDescending(m => m.DateTime).First().DateTime : (DateTime?)null
                    }).ToList() : new List<VehicleDto>()
                });

                return result.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Hatlar araçları ile birlikte listelenirken bir hata oluştu.", ex);
            }
        }

        public LineWithVehiclesDto? FindByIdWithVehicles(int id, bool trackChanges)
        {
            try
            {
                
                var line = _manager.LineRepository.FindByCondition(l => l.Id == id, trackChanges).FirstOrDefault();
                
                if (line == null)
                {
                    return null;
                }

                return new LineWithVehiclesDto
                {
                    Id = line.Id,
                    LineId = line.LineId,
                    Vehicles = line.Vehicles != null ? line.Vehicles.Select(v => new VehicleDto
                    {
                        Id = v.Id,
                        DoorNo = v.DoorNo,
                        LineId = v.LineId,
                        NumberPlate = v.NumberPlate,
                        TotalMaintenanceCost = v.MaintenanceRecords != null ? v.MaintenanceRecords.Sum(m => m.Cost) : 0,
                        TotalMaintenanceCount = v.MaintenanceRecords != null ? v.MaintenanceRecords.Count : 0,
                        LastMaintenanceDate = v.MaintenanceRecords != null && v.MaintenanceRecords.Any() ? v.MaintenanceRecords.OrderByDescending(m => m.DateTime).First().DateTime : (DateTime?)null
                    }).ToList() : new List<VehicleDto>()
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Hat araçları ile birlikte alınırken bir hata oluştu.", ex);
            }
        }
    }
}
