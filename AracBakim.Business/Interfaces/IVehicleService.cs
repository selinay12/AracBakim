using AracBakim.Entities.DTOs;
using AracBakim.Entities.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AracBakim.Business.Interfaces
{
    public interface IVehicleService
    {
        // Async methods
        Task<IEnumerable<Vehicle>> GetAllAsync();
        Task<Vehicle> GetByIdAsync(int id);
        Task AddAsync(VehicleDto vehicleDto);
        Task UpdateAsync(VehicleDto vehicleDto);
        Task DeleteAsync(int id);
        
        // DTO methods
        VehicleDto GetByIdWithDto(int id);
        void CreateWithDto(VehicleDto vehicleDto);
        void UpdateWithDto(VehicleDto vehicleDto);
        void DeleteWithDto(VehicleDto vehicleDto);
        IQueryable<VehicleDto> FindAllWithDto(bool track);
        
        // Detail methods
        IQueryable<VehicleDetailDto> FindAllWithDetails(bool track);
        VehicleDetailDto GetByIdWithDetails(int id);
    }
}
