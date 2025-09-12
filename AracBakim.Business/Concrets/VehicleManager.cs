using AracBakim.Business.Interfaces;
using AracBakim.DataAccess.Interfaces;
using AracBakim.Entities.DTOs;
using AracBakim.Entities.Entity;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace AracBakim.Business.Concrets
{
    public class VehicleManager : IVehicleService
    {

        private readonly IRepositoryManager _manager;
        private readonly IMapper _mapper;
        private readonly IloggerService _logger;

        public VehicleManager(IRepositoryManager manager, IMapper mapper, IloggerService logger)
        {
            _manager=manager;
            _mapper=mapper;
            _logger=logger;

        }

        public void CreateWithDto(VehicleDto vehicleDto)
        {
            var exist = _manager.VehicleRepository
                .FindByCondition(v => v.NumberPlate.ToLower() == vehicleDto.NumberPlate.ToLower(), false)
                .Any();

            if (exist)
                throw new InvalidOperationException($"Bu plakada ({vehicleDto.NumberPlate}) zaten bir araç kayıtlıdır.");

            try
            {
                var vehicle = _mapper.Map<Vehicle>(vehicleDto);
                vehicle.NumberPlate = vehicle.NumberPlate.ToUpper(); // Plakayı büyük harfe çevir
                _manager.VehicleRepository.Create(vehicle);
                _manager.Save();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Araç kaydı oluşturulurken bir hata oluştu.", ex);
            }
            


        }

        public void DeleteWithDto(VehicleDto vehicleDto,AppUser user)
        {
            if (vehicleDto == null)
                throw new ArgumentNullException(nameof(vehicleDto), "Silinecek araç bilgisi boş olamaz.");

            if (vehicleDto.Id <= 0)
                throw new ArgumentException("Geçerli bir araç ID'si belirtilmelidir.", nameof(vehicleDto.Id));

            
            var exist= _manager.VehicleRepository
                .FindByCondition(v => v.Id == vehicleDto.Id, false)
                .FirstOrDefault();

            if (exist == null)
                throw new InvalidOperationException($"ID'si {vehicleDto.Id} olan araç bulunamadı.");

          
            try
            {
                var vehicle = _mapper.Map<Vehicle>(vehicleDto);
                _manager.VehicleRepository.Delete(vehicle);
                _manager.Save();
                _logger.LogDelete(vehicle,user);

            }
            catch (Exception ex)
            {
                _logger.LogError("Araç kaydı silinirken hata oluştu.", ex);

                throw new InvalidOperationException("Araç kaydı silinirken bir hata oluştu.", ex);
            }


        }

        public IQueryable<VehicleDto> FindAllWithDto(bool track)
        {
            try
            {
                var vehicles = _manager.VehicleRepository.FindAll(track);

                if (vehicles == null)
                    throw new InvalidOperationException("Araç kayıtları alınırken bir hata oluştu.");

                return _mapper.ProjectTo<VehicleDto>(vehicles);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Araç kayıtları listelenirken bir hata oluştu.", ex);
            }
        }

        public VehicleDto GetByIdWithDto(int id)
        {

            if (id <= 0)
                throw new ArgumentException("Geçerli bir ID belirtilmelidir.", nameof(id));

            try
            {
                var vehicle = _manager.VehicleRepository
                    .FindByCondition(v => v.Id == id, false)
                    .FirstOrDefault();

                if (vehicle == null)
                    throw new InvalidOperationException($"ID'si {id} olan araç bulunamadı.");

                return _mapper.Map<VehicleDto>(vehicle);
            }
            catch (Exception ex) when (!(ex is InvalidOperationException))
            {
                throw new InvalidOperationException("Araç kaydı alınırken bir hata oluştu.", ex);
            }
        }

        public void UpdateWithDto(VehicleDto vehicleDto, AppUser user)
        {

            if (vehicleDto == null)
                throw new ArgumentNullException(nameof(vehicleDto), "Güncellenecek araç bilgisi boş olamaz.");

            if (vehicleDto.Id <= 0)
                throw new ArgumentException("Geçerli bir araç ID'si belirtilmelidir.", nameof(vehicleDto.Id));

            var existingVehicle = _manager.VehicleRepository
                .FindByCondition(v => v.Id == vehicleDto.Id, false)
                .FirstOrDefault();

            if (existingVehicle == null)
                throw new InvalidOperationException($"ID'si {vehicleDto.Id} olan araç bulunamadı.");

            var duplicateVehicle = _manager.VehicleRepository
                .FindByCondition(v => v.NumberPlate.ToLower() == vehicleDto.NumberPlate.ToLower() &&
                                     v.Id != vehicleDto.Id, false)
                .Any();

            if (duplicateVehicle)
                throw new InvalidOperationException($"Bu plakada ({vehicleDto.NumberPlate}) başka bir araç kayıtlıdır.");

            try
            {
                var vehicle = _mapper.Map<Vehicle>(vehicleDto);
                vehicle.NumberPlate = vehicle.NumberPlate.ToUpper(); 
                _manager.VehicleRepository.Update(vehicle);
                _manager.Save();
                _logger.LogUpdate(existingVehicle, vehicle,user);

            }
            catch (Exception ex)
            {
                _logger.LogError("Araç kaydı güncellenirken hata oluştu.", ex);

                throw new InvalidOperationException("Araç kaydı güncellenirken bir hata oluştu.", ex);
            }

        }

        public async Task AddAsync(VehicleDto vehicleDto)
        {
            await Task.Run(() => CreateWithDto(vehicleDto));
        }

        public async Task UpdateAsync(VehicleDto vehicleDto,AppUser user)
        {
            await Task.Run(() => UpdateWithDto(vehicleDto,user));
        }

        public async Task<IEnumerable<Vehicle>> GetAllAsync()
        {
            try
            {
                var vehicles = _manager.VehicleRepository.FindAll(false);
                return await Task.FromResult(vehicles.ToList());
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Araç listesi alınırken bir hata oluştu.", ex);
            }
        }

        public async Task<Vehicle> GetByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Geçerli bir ID belirtilmelidir.", nameof(id));

            try
            {
                var vehicle = _manager.VehicleRepository
                    .FindByCondition(v => v.Id == id, false)
                    .FirstOrDefault();

                if (vehicle == null)
                    throw new InvalidOperationException($"ID'si {id} olan araç bulunamadı.");

                return await Task.FromResult(vehicle);
            }
            catch (Exception ex) when (!(ex is InvalidOperationException))
            {
                throw new InvalidOperationException("Araç kaydı alınırken bir hata oluştu.", ex);
            }
        }

        public async Task DeleteAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Geçerli bir araç ID'si belirtilmelidir.", nameof(id));

            var existingVehicle = _manager.VehicleRepository
                .FindByCondition(v => v.Id == id, false)
                .FirstOrDefault();

            if (existingVehicle == null)
                throw new InvalidOperationException($"ID'si {id} olan araç bulunamadı.");

            try
            {
                _manager.VehicleRepository.Delete(existingVehicle);
                _manager.Save();
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Araç kaydı silinirken bir hata oluştu.", ex);
            }
        }

        public IQueryable<VehicleDetailDto> FindAllWithDetails(bool track)
        {
            try
            {
                
                var vehicles = _manager.VehicleRepository.FindAll(track).ToList();
                
                
                if (vehicles == null || !vehicles.Any())
                    return Enumerable.Empty<VehicleDetailDto>().AsQueryable();

                var allMaintenanceRecords = _manager.MaintenanceRepository.FindAll(false).ToList();
                
                var allLines = _manager.LineRepository.FindAll(false).ToList();
                var lineDictionary = allLines.ToDictionary(l => l.Id, l => l.LineId);
                
                var maintenanceGroups = allMaintenanceRecords
                    .GroupBy(m => m.VehicleId)
                    .ToDictionary(g => g.Key, g => g.ToList());

                var vehicleDetails = vehicles.Select(v => new VehicleDetailDto
                {
                    Id = v.Id,
                    DoorNo = v.DoorNo,
                    LineId = v.LineId,
                    LineName = lineDictionary.ContainsKey(v.LineId) ? lineDictionary[v.LineId] : "Bilinmeyen Hat",
                    NumberPlate = v.NumberPlate,
                    TotalMaintenanceCost = maintenanceGroups.ContainsKey(v.Id) 
                        ? maintenanceGroups[v.Id].Sum(m => m.Cost) 
                        : 0,
                    LastMaintenanceDate = maintenanceGroups.ContainsKey(v.Id) 
                        ? maintenanceGroups[v.Id].OrderByDescending(m => m.DateTime).FirstOrDefault()?.DateTime 
                        : null,
                    TotalMaintenanceCount = maintenanceGroups.ContainsKey(v.Id) 
                        ? maintenanceGroups[v.Id].Count 
                        : 0
                });

                var result = vehicleDetails.AsQueryable();
                
                return result;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Araç detayları listelenirken bir hata oluştu.", ex);
            }
        }

        public VehicleDetailDto GetByIdWithDetails(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Geçerli bir ID belirtilmelidir.", nameof(id));

            try
            {
                var vehicle = _manager.VehicleRepository
                    .FindByCondition(v => v.Id == id, false)
                    .FirstOrDefault();

                if (vehicle == null)
                    throw new InvalidOperationException($"ID'si {id} olan araç bulunamadı.");

                var line = _manager.LineRepository
                    .FindByCondition(l => l.Id == vehicle.LineId, false)
                    .FirstOrDefault();

                var maintenanceRecords = _manager.MaintenanceRepository
                    .FindByCondition(m => m.VehicleId == vehicle.Id, false)
                    .ToList();

                var vehicleDetail = new VehicleDetailDto
                {
                    Id = vehicle.Id,
                    DoorNo = vehicle.DoorNo,
                    LineId = vehicle.LineId,
                    LineName = line?.LineId ?? "Bilinmeyen Hat",
                    NumberPlate = vehicle.NumberPlate,
                    TotalMaintenanceCost = maintenanceRecords.Sum(m => m.Cost),
                    LastMaintenanceDate = maintenanceRecords
                        .OrderByDescending(m => m.DateTime)
                        .FirstOrDefault()?.DateTime,
                    TotalMaintenanceCount = maintenanceRecords.Count
                };

                return vehicleDetail;
            }
            catch (Exception ex) when (!(ex is InvalidOperationException))
            {
                throw new InvalidOperationException("Araç detayı alınırken bir hata oluştu.", ex);
            }
        }
    }

}