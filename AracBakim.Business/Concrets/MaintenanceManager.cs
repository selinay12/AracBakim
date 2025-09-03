using AracBakim.Business.Interfaces;
using AracBakim.DataAccess.Interfaces;
using AracBakim.DataAccess.Repositories;
using AracBakim.Entities.DTOs;
using AracBakim.Entities.Entity;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AracBakim.Business.Concrets
{
    public class MaintenanceManager : IMaintenanceService
    {
        private readonly IRepositoryManager _manager;
        private readonly IMapper _mapper;

        public MaintenanceManager(IRepositoryManager manager, IMapper mapper)
        {
            _manager=manager;
            _mapper=mapper;
        }

        public void CreateWithDto(MaintenanceDto maintenanceDto)
        {
            if( maintenanceDto==null)
                throw new ArgumentNullException(nameof(maintenanceDto), "Bakım bilgisi boş olamaz.");
            if(maintenanceDto.Cost<0)
                throw new ArgumentException("Bakım maliyeti negatif olamaz.", nameof(maintenanceDto.Cost));
            if (maintenanceDto.DateTime > DateTime.Now)
                throw new ArgumentException("Bakım tarihi gelecek bir tarih olamaz.", nameof(maintenanceDto.DateTime));

            if (maintenanceDto.VehicleId <= 0)
                throw new ArgumentException("Geçerli bir araç ID'si belirtilmelidir.", nameof(maintenanceDto.VehicleId));


            var Exist = _manager.VehicleRepository
                .FindByCondition(v => v.Id==maintenanceDto.VehicleId , false)
                .Any();
            if (!Exist)
                throw new InvalidOperationException($"ID'si {maintenanceDto.VehicleId} olan araç bulunamadı.");

            try
            {
                // Sadece gerekli alanları içeren yeni bir MaintenanceTracking oluştur
                var maintenance = new MaintenanceTracking
                {
                    DateTime = maintenanceDto.DateTime,
                    Description = maintenanceDto.Description,
                    Cost = maintenanceDto.Cost,
                    VehicleId = maintenanceDto.VehicleId
                };
                
                _manager.MaintenanceRepository.Create(maintenance);
                _manager.Save();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Bakım kaydı oluşturulurken bir hata oluştu.", ex);
            }
        }



        public void DeleteWithDto(MaintenanceDto maintenanceDto)
        {
            if (maintenanceDto == null)
                throw new ArgumentNullException(nameof(maintenanceDto), "Silinecek bakım bilgisi boş olamaz.");

            if (maintenanceDto.Id <= 0)
                throw new ArgumentException("Geçerli bir bakım ID'si belirtilmelidir.", nameof(maintenanceDto.Id));

            var exist= _manager.MaintenanceRepository
                .FindByCondition(m => m.Id == maintenanceDto.Id, false)
                .FirstOrDefault();

            if (exist == null)
                throw new InvalidOperationException($"ID'si {maintenanceDto.Id} olan bakım kaydı bulunamadı.");

            try
            {
                _manager.MaintenanceRepository.Delete(exist);
                _manager.Save();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Bakım kaydı silinirken bir hata oluştu.", ex);
            }
           
        }

        public IQueryable<MaintenanceDto> FindAllWithDto(bool track)
        {
            try
            {
                var maintenances = _manager.MaintenanceRepository.FindAll(track).ToList();

                if (maintenances == null || !maintenances.Any())
                    return Enumerable.Empty<MaintenanceDto>().AsQueryable();

                // Tüm araçları tek seferde al
                var allVehicles = _manager.VehicleRepository.FindAll(false).ToList();
                var vehicleDict = allVehicles.ToDictionary(v => v.Id, v => v);

                var result = maintenances.Select(m => 
                {
                    var maintenanceDto = _mapper.Map<MaintenanceDto>(m);
                    var vehicle = vehicleDict.ContainsKey(m.VehicleId) ? vehicleDict[m.VehicleId] : null;

                    if (vehicle != null)
                    {
                        maintenanceDto.VehicleNumberPlate = vehicle.NumberPlate;
                        maintenanceDto.VehicleDoorNo = vehicle.DoorNo;
                        maintenanceDto.VehicleLineId = vehicle.LineId;
                    }

                    return maintenanceDto;
                });

                return result.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Bakım kayıtları listelenirken bir hata oluştu.", ex);
            }
        }

        public IQueryable<MaintenanceWithVehicleDto> FindAllWithVehicleDetails(bool track)
        {
            try
            {
                var maintenances = _manager.MaintenanceRepository.FindAll(track).ToList();
                
                if (maintenances == null || !maintenances.Any())
                    return Enumerable.Empty<MaintenanceWithVehicleDto>().AsQueryable();

                // Debug için log ekleyelim
                Console.WriteLine($"Found {maintenances.Count} maintenance records");
                
                // Tüm araçları tek seferde al
                var allVehicles = _manager.VehicleRepository.FindAll(false).ToList();
                var vehicleDict = allVehicles.ToDictionary(v => v.Id, v => v);
                
                Console.WriteLine($"Found {allVehicles.Count} vehicles");
                
                var result = maintenances.Select(m => 
                {
                    var vehicle = vehicleDict.ContainsKey(m.VehicleId) ? vehicleDict[m.VehicleId] : null;
                    
                    // Debug için log ekleyelim
                    Console.WriteLine($"Maintenance ID: {m.Id}, VehicleId: {m.VehicleId}, Vehicle: {(vehicle != null ? $"{vehicle.NumberPlate} - {vehicle.DoorNo}" : "NOT FOUND")}");
                    
                    return new MaintenanceWithVehicleDto
                    {
                        Id = m.Id,
                        DateTime = m.DateTime,
                        Description = m.Description,
                        Cost = m.Cost,
                        VehicleId = m.VehicleId,
                        VehicleNumberPlate = vehicle?.NumberPlate ?? "Araç Bulunamadı",
                        VehicleDoorNo = vehicle?.DoorNo ?? "N/A",
                        VehicleLineId = vehicle?.LineId ?? "N/A"
                    };
                });

                return result.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Bakım kayıtları araç bilgileri ile alınırken bir hata oluştu.", ex);
            }
        }

        public MaintenanceWithVehicleDto GetByIdWithVehicleDetails(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Geçerli bir ID belirtilmelidir.", nameof(id));

            try
            {
                var maintenance = _manager.MaintenanceRepository
                    .FindByCondition(m => m.Id == id, false)
                    .FirstOrDefault();

                if (maintenance == null)
                    throw new InvalidOperationException($"ID'si {id} olan bakım kaydı bulunamadı.");

                // Araç bilgisini al
                var vehicle = _manager.VehicleRepository
                    .FindByCondition(v => v.Id == maintenance.VehicleId, false)
                    .FirstOrDefault();

                return new MaintenanceWithVehicleDto
                {
                    Id = maintenance.Id,
                    DateTime = maintenance.DateTime,
                    Description = maintenance.Description,
                    Cost = maintenance.Cost,
                    VehicleId = maintenance.VehicleId,
                    VehicleNumberPlate = vehicle?.NumberPlate ?? "Araç Bulunamadı",
                    VehicleDoorNo = vehicle?.DoorNo ?? "N/A",
                    VehicleLineId = vehicle?.LineId ?? "N/A"
                };
            }
            catch (Exception ex) when (!(ex is InvalidOperationException))
            {
                throw new InvalidOperationException("Bakım kaydı araç bilgileri ile alınırken bir hata oluştu.", ex);
            }
        }

        public IQueryable<MaintenanceTracking> GetByDateRange(DateTime startDate, DateTime endDate, bool trackChanges)
        {
            if (startDate == default(DateTime))
                throw new ArgumentException("Başlangıç tarihi geçersiz.", nameof(startDate));

            if (endDate == default(DateTime))
                throw new ArgumentException("Bitiş tarihi geçersiz.", nameof(endDate));

            if (startDate > endDate)
                throw new ArgumentException("Başlangıç tarihi bitiş tarihinden sonra olamaz.");

            if (startDate > DateTime.Now)
                throw new ArgumentException("Başlangıç tarihi gelecek bir tarih olamaz.");

            try
            {
                return _manager.MaintenanceRepository.GetByDateRange(startDate, endDate, trackChanges);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Tarih aralığına göre bakım kayıtları alınırken bir hata oluştu.", ex);
            }

        }

        public MaintenanceDto GetByIdWithDto(int id)
        {

            if (id <= 0)
                throw new ArgumentException("Geçerli bir ID belirtilmelidir.", nameof(id));

            try
            {
                var maintenance = _manager.MaintenanceRepository
                    .FindByCondition(m => m.Id == id, false)
                    .FirstOrDefault();

                if (maintenance == null)
                    throw new InvalidOperationException($"ID'si {id} olan bakım kaydı bulunamadı.");

                var maintenanceDto = _mapper.Map<MaintenanceDto>(maintenance);

                // Araç bilgilerini al
                var vehicle = _manager.VehicleRepository
                    .FindByCondition(v => v.Id == maintenance.VehicleId, false)
                    .FirstOrDefault();

                if (vehicle != null)
                {
                    maintenanceDto.VehicleNumberPlate = vehicle.NumberPlate;
                    maintenanceDto.VehicleDoorNo = vehicle.DoorNo;
                    maintenanceDto.VehicleLineId = vehicle.LineId;

                    // İstatistik verilerini hesapla
                    var vehicleMaintenances = _manager.MaintenanceRepository
                        .FindByCondition(m => m.VehicleId == maintenance.VehicleId, false)
                        .ToList();

                    maintenanceDto.TotalMaintenanceCount = vehicleMaintenances.Count;
                    maintenanceDto.TotalMaintenanceCost = vehicleMaintenances.Sum(m => m.Cost);
                    
                    var lastMaintenance = vehicleMaintenances
                        .Where(m => m.Id != maintenance.Id) // Mevcut kayıt hariç
                        .OrderByDescending(m => m.DateTime)
                        .FirstOrDefault();
                    
                    maintenanceDto.LastMaintenanceDate = lastMaintenance?.DateTime;
                }

                return maintenanceDto;
            }
            catch (Exception ex) when (!(ex is InvalidOperationException))
            {
                throw new InvalidOperationException("Bakım kaydı alınırken bir hata oluştu.", ex);
            }

        }

        public IQueryable<MaintenanceTracking> GetByVehicle(int vehicleId, bool track)
        {
            if (vehicleId <= 0)
                throw new ArgumentException("Geçerli bir araç ID'si belirtilmelidir.", nameof(vehicleId));

           
            var Exist = _manager.VehicleRepository
                .FindByCondition(v => v.Id == vehicleId, false)
                .Any();

            if (!Exist)
                throw new InvalidOperationException($"ID'si {vehicleId} olan araç bulunamadı.");

            try
            {
                return _manager.MaintenanceRepository.GetByVehicle(vehicleId, track);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Araç bakım kayıtları alınırken bir hata oluştu.", ex);
            }
        }

        public decimal GetTotalCostByVehicle(int vehicleId)
        {
            if (vehicleId <= 0)
                throw new ArgumentException("Geçerli bir araç ID'si belirtilmelidir.", nameof(vehicleId));

            var vehicleExists = _manager.VehicleRepository
                .FindByCondition(v => v.Id == vehicleId, false)
                .Any();

            if (!vehicleExists)
                throw new InvalidOperationException($"ID'si {vehicleId} olan araç bulunamadı.");

            try
            {
                var totalCost = _manager.MaintenanceRepository.GetTotalCostByVehicle(vehicleId);
                return totalCost >= 0 ? totalCost : 0;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Toplam maliyet hesaplanırken bir hata oluştu.", ex);
            }
        }

        public decimal GetTotalCostByVehicleAndYear(int vehicleId, int year)
        {

            if (vehicleId <= 0)
                throw new ArgumentException("Geçerli bir araç ID'si belirtilmelidir.", nameof(vehicleId));

            if (year < 2000 || year > DateTime.Now.Year)
                throw new ArgumentException("Geçerli bir yıl belirtilmelidir (2000 - günümüz).", nameof(year));


            var vehicleExists = _manager.VehicleRepository
                .FindByCondition(v => v.Id == vehicleId, false)
                .Any();

            if (!vehicleExists)
                throw new InvalidOperationException($"ID'si {vehicleId} olan araç bulunamadı.");

            try
            {
                var totalCost = _manager.MaintenanceRepository.GetTotalCostByVehicleAndYear(vehicleId, year);
                return totalCost >= 0 ? totalCost : 0;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Yıllık maliyet hesaplanırken bir hata oluştu.", ex);
            }
        }
        public IDictionary<int, decimal> GetYearlyCosts()
        {
            try
            {
                var yearlyCosts = _manager.MaintenanceRepository.GetYearlyCosts();

                if (yearlyCosts == null)
                    return new Dictionary<int, decimal>();

                return yearlyCosts;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Yıllık maliyetler hesaplanırken bir hata oluştu.", ex);
            }
        }

        // Async metodlar
        public async Task<IEnumerable<MaintenanceTracking>> GetAllAsync()
        {
            try
            {
                var maintenances = _manager.MaintenanceRepository.FindAll(false);
                return await Task.FromResult(maintenances.ToList());
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Bakım kayıtları alınırken bir hata oluştu.", ex);
            }
        }

        public async Task<MaintenanceTracking> GetByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Geçerli bir ID belirtilmelidir.", nameof(id));

            try
            {
                var maintenance = _manager.MaintenanceRepository
                    .FindByCondition(m => m.Id == id, false)
                    .FirstOrDefault();

                if (maintenance == null)
                    throw new InvalidOperationException($"ID'si {id} olan bakım kaydı bulunamadı.");

                return await Task.FromResult(maintenance);
            }
            catch (Exception ex) when (!(ex is InvalidOperationException))
            {
                throw new InvalidOperationException("Bakım kaydı alınırken bir hata oluştu.", ex);
            }
        }

        public async Task<IEnumerable<MaintenanceTracking>> GetByVehicleIdAsync(int vehicleId)
        {
            if (vehicleId <= 0)
                throw new ArgumentException("Geçerli bir araç ID'si belirtilmelidir.", nameof(vehicleId));

            var vehicleExists = _manager.VehicleRepository
                .FindByCondition(v => v.Id == vehicleId, false)
                .Any();

            if (!vehicleExists)
                throw new InvalidOperationException($"ID'si {vehicleId} olan araç bulunamadı.");

            try
            {
                var maintenances = _manager.MaintenanceRepository.GetByVehicle(vehicleId, false);
                return await Task.FromResult(maintenances.ToList());
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Araç bakım kayıtları alınırken bir hata oluştu.", ex);
            }
        }

        public async Task AddAsync(MaintenanceTracking maintenance)
        {
            if (maintenance == null)
                throw new ArgumentNullException(nameof(maintenance), "Bakım bilgisi boş olamaz.");

            if (maintenance.Cost < 0)
                throw new ArgumentException("Bakım maliyeti negatif olamaz.", nameof(maintenance.Cost));

            if (maintenance.DateTime > DateTime.Now)
                throw new ArgumentException("Bakım tarihi gelecek bir tarih olamaz.", nameof(maintenance.DateTime));

            if (maintenance.VehicleId <= 0)
                throw new ArgumentException("Geçerli bir araç ID'si belirtilmelidir.", nameof(maintenance.VehicleId));

            var vehicleExists = _manager.VehicleRepository
                .FindByCondition(v => v.Id == maintenance.VehicleId, false)
                .Any();

            if (!vehicleExists)
                throw new InvalidOperationException($"ID'si {maintenance.VehicleId} olan araç bulunamadı.");

            try
            {
                _manager.MaintenanceRepository.Create(maintenance);
                await Task.Run(() => _manager.Save());
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Bakım kaydı oluşturulurken bir hata oluştu.", ex);
            }
        }

        public async Task UpdateAsync(MaintenanceTracking maintenance)
        {
            if (maintenance == null)
                throw new ArgumentNullException(nameof(maintenance), "Güncellenecek bakım bilgisi boş olamaz.");

            if (maintenance.Id <= 0)
                throw new ArgumentException("Geçerli bir bakım ID'si belirtilmelidir.", nameof(maintenance.Id));

            if (maintenance.Cost < 0)
                throw new ArgumentException("Bakım maliyeti negatif olamaz.", nameof(maintenance.Cost));

            if (maintenance.DateTime > DateTime.Now)
                throw new ArgumentException("Bakım tarihi gelecek bir tarih olamaz.", nameof(maintenance.DateTime));

            if (maintenance.VehicleId <= 0)
                throw new ArgumentException("Geçerli bir araç ID'si belirtilmelidir.", nameof(maintenance.VehicleId));

            var vehicleExists = _manager.VehicleRepository
                .FindByCondition(v => v.Id == maintenance.VehicleId, false)
                .Any();

            if (!vehicleExists)
                throw new InvalidOperationException($"ID'si {maintenance.VehicleId} olan araç bulunamadı.");

            try
            {
                _manager.MaintenanceRepository.Update(maintenance);
                await Task.Run(() => _manager.Save());
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Bakım kaydı güncellenirken bir hata oluştu.", ex);
            }
        }

        public async Task DeleteAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Geçerli bir bakım ID'si belirtilmelidir.", nameof(id));

            var maintenance = _manager.MaintenanceRepository
                .FindByCondition(m => m.Id == id, false)
                .FirstOrDefault();

            if (maintenance == null)
                throw new InvalidOperationException($"ID'si {id} olan bakım kaydı bulunamadı.");

            try
            {
                _manager.MaintenanceRepository.Delete(maintenance);
                await Task.Run(() => _manager.Save());
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Bakım kaydı silinirken bir hata oluştu.", ex);
            }
        }

        public async Task<decimal> GetTotalMaintenanceCostAsync(int vehicleId)
        {
            if (vehicleId <= 0)
                throw new ArgumentException("Geçerli bir araç ID'si belirtilmelidir.", nameof(vehicleId));

            var vehicleExists = _manager.VehicleRepository
                .FindByCondition(v => v.Id == vehicleId, false)
                .Any();

            if (!vehicleExists)
                throw new InvalidOperationException($"ID'si {vehicleId} olan araç bulunamadı.");

            try
            {
                var totalCost = _manager.MaintenanceRepository.GetTotalCostByVehicle(vehicleId);
                return await Task.FromResult(totalCost >= 0 ? totalCost : 0);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Toplam maliyet hesaplanırken bir hata oluştu.", ex);
            }
        }

        public async Task<int> GetTotalMaintenanceCountAsync(int vehicleId)
        {
            if (vehicleId <= 0)
                throw new ArgumentException("Geçerli bir araç ID'si belirtilmelidir.", nameof(vehicleId));

            var vehicleExists = _manager.VehicleRepository
                .FindByCondition(v => v.Id == vehicleId, false)
                .Any();

            if (!vehicleExists)
                throw new InvalidOperationException($"ID'si {vehicleId} olan araç bulunamadı.");

            try
            {
                var maintenances = _manager.MaintenanceRepository.GetByVehicle(vehicleId, false);
                var count = maintenances.Count();
                return await Task.FromResult(count);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Toplam bakım sayısı hesaplanırken bir hata oluştu.", ex);
            }
        }

        public async Task<object> GetMonthlyMaintenanceReportAsync(int year, int month)
        {
            if (year < 2000 || year > DateTime.Now.Year)
                throw new ArgumentException("Geçerli bir yıl belirtilmelidir (2000 - günümüz).", nameof(year));

            if (month < 1 || month > 12)
                throw new ArgumentException("Geçerli bir ay belirtilmelidir (1-12).", nameof(month));

            try
            {
                var maintenances = _manager.MaintenanceRepository.FindAll(false);
                var monthlyMaintenances = maintenances.Where(m => m.DateTime.Year == year && m.DateTime.Month == month);

                var report = new
                {
                    Year = year,
                    Month = month,
                    MonthName = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(month),
                    TotalCost = monthlyMaintenances.Sum(m => m.Cost),
                    TotalCount = monthlyMaintenances.Count(),
                    VehicleBreakdown = monthlyMaintenances
                        .GroupBy(m => m.VehicleId)
                        .Select(g => new
                        {
                            VehicleId = g.Key,
                            Cost = g.Sum(m => m.Cost),
                            Count = g.Count()
                        })
                        .ToList()
                };

                return await Task.FromResult(report);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Aylık bakım raporu oluşturulurken bir hata oluştu.", ex);
            }
        }

        public void UpdateWithDto(MaintenanceDto maintenanceDto)
        {
            if (maintenanceDto == null)
                throw new ArgumentNullException(nameof(maintenanceDto), "Güncellenecek bakım bilgisi boş olamaz.");

            if (maintenanceDto.Id <= 0)
                throw new ArgumentException("Geçerli bir bakım ID'si belirtilmelidir.", nameof(maintenanceDto.Id));

           
            var exist= _manager.MaintenanceRepository
                .FindByCondition(m => m.Id == maintenanceDto.Id, false)
                .FirstOrDefault();

            if (exist == null)
                throw new InvalidOperationException($"ID'si {maintenanceDto.Id} olan bakım kaydı bulunamadı.");

           
            if (maintenanceDto.Cost < 0)
                throw new ArgumentException("Bakım maliyeti negatif olamaz.", nameof(maintenanceDto.Cost));

            if (maintenanceDto.DateTime > DateTime.Now)
                throw new ArgumentException("Bakım tarihi gelecek bir tarih olamaz.", nameof(maintenanceDto.DateTime));

            if (maintenanceDto.VehicleId <= 0)
                throw new ArgumentException("Geçerli bir araç ID'si belirtilmelidir.", nameof(maintenanceDto.VehicleId));

            var vehicleExists = _manager.VehicleRepository
                .FindByCondition(v => v.Id == maintenanceDto.VehicleId, false)
                .Any();

            if (!vehicleExists)
                throw new InvalidOperationException($"ID'si {maintenanceDto.VehicleId} olan araç bulunamadı.");


            try
            {
                var maintenance = _mapper.Map<MaintenanceTracking>(maintenanceDto);
                _manager.MaintenanceRepository.Update(maintenance);
                _manager.Save();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Bakım kaydı güncellenirken bir hata oluştu.", ex);
            }
        }
        


    }

}
