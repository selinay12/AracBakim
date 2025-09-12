using AracBakim.DataAccess.Context;
using AracBakim.DataAccess.Interfaces;
using AracBakim.Entities.Entity;
using Microsoft.EntityFrameworkCore;

namespace AracBakim.DataAccess.Repositories
{
    public class LineRepository : RepositoryBase<Line>, ILineRepository
    {
        public LineRepository(AracBakimDbContext context) : base(context)
        {
        }

       
    }
}
