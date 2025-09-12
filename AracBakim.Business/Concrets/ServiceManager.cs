using AracBakim.Business.Interfaces;
using AracBakim.DataAccess.Interfaces;
using AracBakim.Entities.Entity;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AracBakim.Business.Concrets
{
    public class ServiceManager: IServiceManager
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly Lazy<IVehicleService> _vehicleService;
        private readonly Lazy<IMaintenanceService> _maintenanceService;
        private readonly Lazy<IAuthService> _authService;
        private readonly Lazy<ILineService> _lineService;

        public ServiceManager(IRepositoryManager repositoryManager, IMapper mapper, UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, IConfiguration configuration, IloggerService vehiclelogger ,IloggerService maintenancelogger ,IloggerService lineLogger,IloggerService AuthLogger )
        {
            _repositoryManager = repositoryManager;
            _vehicleService = new Lazy<IVehicleService>(() => new VehicleManager(repositoryManager, mapper,vehiclelogger));
            _maintenanceService = new Lazy<IMaintenanceService>(() => new MaintenanceManager(repositoryManager, mapper,maintenancelogger));
            _authService = new Lazy<IAuthService>(() => new AuthManager(userManager, signInManager, configuration,AuthLogger));
            _lineService = new Lazy<ILineService>(() => new LineManager(repositoryManager, mapper, lineLogger));
        }

        public IVehicleService vehicleService => _vehicleService.Value;

        public IMaintenanceService maintenanceService => _maintenanceService.Value;
        public IAuthService authService => _authService.Value;
        public ILineService lineService => _lineService.Value;
    }
}
