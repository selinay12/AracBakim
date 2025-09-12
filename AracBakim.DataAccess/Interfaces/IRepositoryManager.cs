using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AracBakim.DataAccess.Interfaces
{
    public interface IRepositoryManager
    {
        IVehicleRepository VehicleRepository { get; }
        IMaintenanceRepository MaintenanceRepository { get; }
        ILineRepository LineRepository { get; }
        void Save();
    }
}
