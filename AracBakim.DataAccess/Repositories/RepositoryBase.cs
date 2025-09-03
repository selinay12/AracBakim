using AracBakim.DataAccess.Context;
using AracBakim.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AracBakim.DataAccess.Repositories
{
    public abstract class RepositoryBase<T> : IRepositoryBase<T> where T : class
    {
        protected readonly AracBakimDbContext _aracBakimDb;

        public RepositoryBase(AracBakimDbContext aracBakimDb)
        {
            _aracBakimDb=aracBakimDb;
        }

        public T Create(T entity)
        {
            _aracBakimDb.Set<T>().Add(entity);
            return entity;

        }

        public void Delete(T entity)
        {
            _aracBakimDb.Set<T>().Remove(entity);

        }

        public IQueryable<T> FindAll(bool track) => !track ? _aracBakimDb.Set<T>().AsNoTracking() :
        _aracBakimDb.Set<T>();

       

        public IQueryable<T> FindByCondition(Expression<Func<T, bool>> expression, bool track)=>
       !track? _aracBakimDb.Set<T>().Where(expression).AsNoTracking() :
       _aracBakimDb.Set<T>().Where(expression);

        public T Update(T entity)
        {
            _aracBakimDb.Set<T>().Update(entity);
            return entity;

        }
    }
}
