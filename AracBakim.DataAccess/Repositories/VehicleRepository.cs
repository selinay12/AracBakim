using AracBakim.DataAccess.Context;
using AracBakim.DataAccess.Interfaces;
using AracBakim.Entities.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AracBakim.DataAccess.Repositories
{
    public class VehicleRepository : RepositoryBase<Vehicle>, IVehicleRepository
    {
        public VehicleRepository(AracBakimDbContext aracBakimDb) : base(aracBakimDb)
        {
        }
    }
}
