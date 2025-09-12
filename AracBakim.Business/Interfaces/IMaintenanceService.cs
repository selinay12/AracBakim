using AracBakim.Entities.DTOs;
using AracBakim.Entities.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AracBakim.Business.Interfaces
{
    public interface IMaintenanceService
    {
     
        IQueryable<MaintenanceTracking> GetByVehicle(int vehicleId, bool track);
        IQueryable<MaintenanceTracking> GetByDateRange(DateTime startDate, DateTime endDate, bool trackChanges);
        decimal GetTotalCostByVehicle(int vehicleId);
        decimal GetTotalCostByVehicleAndYear(int vehicleId, int year);
        IDictionary<int, decimal> GetYearlyCosts();
        MaintenanceDto GetByIdWithDto(int id);
        void CreateWithDto(MaintenanceDto maintenanceDto);
        void UpdateWithDto(MaintenanceDto maintenanceDto,AppUser user);
        void DeleteWithDto(MaintenanceDto maintenanceDto,AppUser user);
        IQueryable<MaintenanceDto> FindAllWithDto(bool track);
        
      
        IQueryable<MaintenanceWithVehicleDto> FindAllWithVehicleDetails(bool track);
        MaintenanceWithVehicleDto GetByIdWithVehicleDetails(int id);
    }
}
