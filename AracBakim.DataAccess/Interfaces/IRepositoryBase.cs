using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AracBakim.DataAccess.Interfaces
{
    public interface IRepositoryBase<T> where T: class
    {
         T Create(T entity);
         T Update(T entity);
         void Delete(T entity);
         IQueryable<T> FindAll(bool track);
         IQueryable<T> FindByCondition(Expression<Func<T, bool>> expression, bool track);


    }
}
