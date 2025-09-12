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
       
        Task<IEnumerable<Vehicle>> GetAllAsync();
        Task<Vehicle> GetByIdAsync(int id);
        Task AddAsync(VehicleDto vehicleDto);
        Task UpdateAsync(VehicleDto vehicleDto,AppUser user);
        Task DeleteAsync(int id);
      
        VehicleDto GetByIdWithDto(int id);
        void CreateWithDto(VehicleDto vehicleDto);
        void UpdateWithDto(VehicleDto vehicleDto,AppUser user);
        void DeleteWithDto(VehicleDto vehicleDto,AppUser user);
        IQueryable<VehicleDto> FindAllWithDto(bool track);
        
     
        IQueryable<VehicleDetailDto> FindAllWithDetails(bool track);
        VehicleDetailDto GetByIdWithDetails(int id);
    }
}
