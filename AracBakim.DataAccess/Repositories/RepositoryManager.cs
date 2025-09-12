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
        private readonly Lazy<ILineRepository> lineRepository;

        public RepositoryManager(AracBakimDbContext aracBakimDbContext)
        {
            this.aracBakimDbContext=aracBakimDbContext;
            vehicleRepository=new Lazy<IVehicleRepository>(() => new VehicleRepository(aracBakimDbContext));
            maintenanceRepository=new Lazy<IMaintenanceRepository>(() => new MaintenanceRepository(aracBakimDbContext));
            lineRepository=new Lazy<ILineRepository>(() => new LineRepository(aracBakimDbContext));

        }

        public IVehicleRepository VehicleRepository => vehicleRepository.Value;

        public IMaintenanceRepository MaintenanceRepository => maintenanceRepository.Value;

        public ILineRepository LineRepository => lineRepository.Value;

        public void Save()
        {
            aracBakimDbContext.SaveChanges();
        }
    }
}
