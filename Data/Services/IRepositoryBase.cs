using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace BlazorWithIdentity.Data.Services
{
    public interface IRepositoryBase<T>
    {
        IQueryable<T> FindAll(bool trackChanges);
        Task<T?> FindByConditionAsync(Expression<Func<T, bool>> expression, bool trackChanges);        
        Task CreateAsync(T entity);
        void Remove(T entity);
        void Update(T entity);
        Task SaveAsync();
        
    }
}