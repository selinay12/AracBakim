using AracBakim.DataAccess.Context;
using AracBakim.DataAccess.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AracBakim.DataAccess.Repositories
{
    public class RepositoryManager : IRepositoryManager
    {
        private readonly AracBakimDbContext aracBakimDbContext;
        private readonly Lazy<IVehicleRepository> vehicleRepository;
        private readonly Lazy<IMaintenanceRepository> maintenanceRepository;

        public RepositoryManager(AracBakimDbContext aracBakimDbContext)
        {
            this.aracBakimDbContext=aracBakimDbContext;
            vehicleRepository=new Lazy<IVehicleRepository>(() => new VehicleRepository(aracBakimDbContext));
            maintenanceRepository=new Lazy<IMaintenanceRepository>(() => new MaintenanceRepository(aracBakimDbContext));

        }

        public IVehicleRepository VehicleRepository => vehicleRepository.Value;

        public IMaintenanceRepository MaintenanceRepository => maintenanceRepository.Value;

        public void Save()
        {
            aracBakimDbContext.SaveChanges();
        }
    }
}
