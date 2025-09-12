using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AracBakim.Business.Interfaces
{
    public interface IServiceManager
    {
        IVehicleService vehicleService { get; }
        IMaintenanceService maintenanceService { get; }
        IAuthService authService { get; }
        ILineService lineService { get; }
    }
}
