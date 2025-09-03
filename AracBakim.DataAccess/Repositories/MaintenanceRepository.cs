using AracBakim.DataAccess.Context;
using AracBakim.DataAccess.Interfaces;
using AracBakim.Entities.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AracBakim.DataAccess.Repositories
{
    public class MaintenanceRepository : RepositoryBase<MaintenanceTracking>, IMaintenanceRepository
    {
        public MaintenanceRepository(AracBakimDbContext aracBakimDb) : base(aracBakimDb)
        {
        }

        public IQueryable<MaintenanceTracking> GetByDateRange(DateTime startDate, DateTime endDate, bool trackChanges)
        {
            return FindByCondition(m => m.DateTime>=startDate && m.DateTime<= endDate , trackChanges);
        }

        public IQueryable<MaintenanceTracking> GetByVehicle(int vehicleId, bool track)
        {
            return FindByCondition(m => m.VehicleId == vehicleId, track);

        }

        public decimal GetTotalCostByVehicle(int vehicleId)
        {
            return _aracBakimDb.Set<MaintenanceTracking>()
           .Where(m => m.VehicleId == vehicleId)
           .Sum(m => m.Cost);
        }

        public decimal GetTotalCostByVehicleAndYear(int vehicleId, int year)
        {
            return _aracBakimDb.Set<MaintenanceTracking>()
            .Where(m => m.VehicleId == vehicleId && m.DateTime.Year == year)
            .Sum(m => m.Cost);
        }

        public IDictionary<int, decimal> GetYearlyCosts()
        {

            return _aracBakimDb.Set<MaintenanceTracking>()
                .GroupBy(m => m.DateTime.Year)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(m => m.Cost)
                );
        }



        
    }
}
