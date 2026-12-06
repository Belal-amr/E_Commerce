using E_Commerce.Domain.Common;
using E_Commerce.Domain.Contract;
using E_Commerce.Infrastructure.Data;
using E_Commerce.Infrastructure.Specifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Repositories
{
    public class GenericRepository<TEntity, TKey>(StoreDbContext dbContext) : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public void Add(TEntity entity) => dbContext.Set<TEntity>().Add(entity);

        

        public void Delete(TEntity entity)=> dbContext.Set<TEntity>().Remove(entity);



        public async Task<IReadOnlyList<TEntity>> GetAllAsync(bool asNoTracking = false, CancellationToken ct = default)
        => asNoTracking ? 
            await dbContext.Set<TEntity>().AsNoTracking().ToListAsync(ct) 
          : await dbContext.Set<TEntity>().ToListAsync(ct);

        public async Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecification<TEntity, TKey> spec, CancellationToken ct = default)
        {
            //IQueryable<TEntity> query = dbContext.Set<TEntity>(); //Entry Point  //dbcontext.Products
            //if(spec != null && spec.IncludeExpressions.Any())
            //{
            //    foreach (var expression in spec.IncludeExpressions)
            //    {
            //        query = query.Include(expression);
            //    }
            //}

            var query = SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), spec);
            return await query.ToListAsync(ct);
        }

        public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default)
        => await dbContext.Set<TEntity>().FindAsync(id, ct);

        public async Task<TEntity?> GetByIdAsync(ISpecification<TEntity, TKey> spec, CancellationToken ct = default)
        {
            var query = SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), spec);
            return await query.FirstOrDefaultAsync(ct);
        }

        public void Update(TEntity entity) => dbContext.Set<TEntity>().Update(entity);

        public Task<int> CountAsync(ISpecification<TEntity, TKey> spec, CancellationToken ct = default)
        {
            return SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), spec).CountAsync(ct);
        }


    }
}
