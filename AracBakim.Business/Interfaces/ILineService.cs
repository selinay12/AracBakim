using AracBakim.Entities.DTOs;
using AracBakim.Entities.Entity;

namespace AracBakim.Business.Interfaces
{
    public interface ILineService
    {
        IQueryable<LineDto> FindAll(bool trackChanges);
        LineDto? FindById(int id, bool trackChanges);
        LineDto Create(LineCreateDto lineCreateDto);
        void Update(LineUpdateDto lineUpdateDto,AppUser user);
        void Delete(int id,AppUser user);
        bool Exists(int id);
        bool ExistsByLineId(string lineId);
        IQueryable<LineWithVehiclesDto> FindAllWithVehicles(bool trackChanges);
        LineWithVehiclesDto? FindByIdWithVehicles(int id, bool trackChanges);
    }
}
