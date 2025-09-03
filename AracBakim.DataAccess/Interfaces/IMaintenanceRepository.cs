using AracBakim.Entities.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AracBakim.DataAccess.Interfaces
{
    public interface IMaintenanceRepository:IRepositoryBase<MaintenanceTracking>

    {
        IQueryable<MaintenanceTracking> GetByVehicle(int vehicleId, bool track);
        IQueryable<MaintenanceTracking> GetByDateRange(DateTime startDate, DateTime endDate, bool trackChanges);

        decimal GetTotalCostByVehicle(int vehicleId);
        decimal GetTotalCostByVehicleAndYear(int vehicleId, int year);
        IDictionary<int, decimal> GetYearlyCosts();

    }
}
