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
        // Async methods
        Task<IEnumerable<MaintenanceTracking>> GetAllAsync();
        Task<MaintenanceTracking> GetByIdAsync(int id);
        Task<IEnumerable<MaintenanceTracking>> GetByVehicleIdAsync(int vehicleId);
        Task AddAsync(MaintenanceTracking maintenance);
        Task UpdateAsync(MaintenanceTracking maintenance);
        Task DeleteAsync(int id);
        Task<decimal> GetTotalMaintenanceCostAsync(int vehicleId);
        Task<int> GetTotalMaintenanceCountAsync(int vehicleId);
        Task<object> GetMonthlyMaintenanceReportAsync(int year, int month);
        
        // Existing methods
        IQueryable<MaintenanceTracking> GetByVehicle(int vehicleId, bool track);
        IQueryable<MaintenanceTracking> GetByDateRange(DateTime startDate, DateTime endDate, bool trackChanges);
        decimal GetTotalCostByVehicle(int vehicleId);
        decimal GetTotalCostByVehicleAndYear(int vehicleId, int year);
        IDictionary<int, decimal> GetYearlyCosts();
        MaintenanceDto GetByIdWithDto(int id);
        void CreateWithDto(MaintenanceDto maintenanceDto);
        void UpdateWithDto(MaintenanceDto maintenanceDto);
        void DeleteWithDto(MaintenanceDto maintenanceDto);
        IQueryable<MaintenanceDto> FindAllWithDto(bool track);
        
        // New methods for maintenance with vehicle details
        IQueryable<MaintenanceWithVehicleDto> FindAllWithVehicleDetails(bool track);
        MaintenanceWithVehicleDto GetByIdWithVehicleDetails(int id);
    }
}
