using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace BlazorWithIdentity.Data.Services
{
    public abstract class RepositoryBase<T> : IRepositoryBase<T> where T : class, new()
    {
        
        private readonly ApplicationDbContext _context;
        protected RepositoryBase(ApplicationDbContext context)
        {
            
            _context = context;
        }
        
        public async Task CreateAsync(T entity)
        {
            
            await _context.Set<T>().AddAsync(entity);
        }

        public IQueryable<T> FindAll(bool trackChanges)
        {
             return  trackChanges
                ?  _context.Set<T>() //değişiklikleri izle ve işlemi yap
                :  _context.Set<T>().AsNoTracking(); // değişiklikleri izlemeden işlemi yap
        }

        public async Task<T?> FindByConditionAsync(Expression<Func<T, bool>> expression, bool trackChanges)
        {
            return  trackChanges
                ? await _context.Set<T>().Where(expression).SingleOrDefaultAsync() // bir ürün getir değişikliği izle
                : await _context.Set<T>().Where(expression).AsNoTracking().SingleOrDefaultAsync(); // değişiklikleri izlemeden işlemi yap
        }        

        public void Remove(T entity)
        {
            _context.Set<T>().Remove(entity);
        }

        public void Update(T entity)
        {
            _context.Set<T>().Update(entity);
        }
        public async Task SaveAsync()
        {
           await _context.SaveChangesAsync();
        }
    }
}