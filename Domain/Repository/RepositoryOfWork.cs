using Domain.DBContext;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Domain.Repository
{
    public class RepositoryOfWork : IRepositoryOfWork
    {
        protected readonly Context dbcontext;

        public RepositoryOfWork(Context dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        #region Queries & Projection (Read-Only)

        public async Task<IEnumerable<TResult>> FindQueryable<TEntity, TResult>(Expression<Func<TEntity, bool>> filter = null, Expression<Func<TEntity, TResult>> selector = null) where TEntity : class
        {
            IQueryable<TEntity> query = dbcontext.Set<TEntity>().AsNoTracking();
            if (filter != null) query = query.Where(filter);

            if (selector != null)
                return await query.Select(selector).ToListAsync();

            return (IEnumerable<TResult>)await query.ToListAsync();
        }

        public async Task<IEnumerable<TEntity>> GetAll<TEntity>() where TEntity : class
        {
            return await dbcontext.Set<TEntity>().AsNoTracking().ToListAsync();
        }

        public async Task<TEntity> GetById<TEntity>(long id) where TEntity : class
        {
            var entity = await dbcontext.Set<TEntity>().FindAsync(id);
            if (entity != null) dbcontext.Entry(entity).State = EntityState.Detached;
            return entity;
        }

        public async Task<TEntity> GetById<TEntity>(int id) where TEntity : class
        {
            var entity = await dbcontext.Set<TEntity>().FindAsync(id);
            if (entity != null) dbcontext.Entry(entity).State = EntityState.Detached;
            return entity;
        }

        public async Task<bool> Existence<TEntity>(long id) where TEntity : class
        {
            var entity = await dbcontext.Set<TEntity>().FindAsync(id);
            if (entity != null)
            {
                dbcontext.Entry(entity).State = EntityState.Detached;
                return true;
            }
            return false;
        }

        public async Task<bool> Existence<TEntity>(Expression<Func<TEntity, bool>> query) where TEntity : class
        {
            return await dbcontext.Set<TEntity>().AnyAsync(query);
        }

        #endregion

        #region Counting & Aggregation

        public async Task<int> Count<TEntity>() where TEntity : class
        {
            return await dbcontext.Set<TEntity>().CountAsync();
        }

        public async Task<int> Count<TEntity>(Expression<Func<TEntity, bool>> query) where TEntity : class
        {
            return await dbcontext.Set<TEntity>().CountAsync(query);
        }

        public async Task<int> SumInt<TEntity>(Expression<Func<TEntity, int>> selector) where TEntity : class
        {
            return await dbcontext.Set<TEntity>().SumAsync(selector);
        }

        public async Task<decimal> SumDecimal<TEntity>(Expression<Func<TEntity, decimal>> selector) where TEntity : class
        {
            return await dbcontext.Set<TEntity>().SumAsync(selector);
        }

        #endregion

        #region Commands (Add, Update, Delete)

        public async Task<bool> Add<TEntity>(TEntity entity) where TEntity : class
        {
            await dbcontext.Set<TEntity>().AddAsync(entity);
            return await SaveInternal();
        }

        public async Task<bool> AddRange<TEntity>(IEnumerable<TEntity> entities) where TEntity : class
        {
            await dbcontext.Set<TEntity>().AddRangeAsync(entities);
            return await SaveInternal();
        }

        public async Task<bool> Update<TEntity>(TEntity entity) where TEntity : class
        {
            dbcontext.Set<TEntity>().Update(entity);
            return await SaveInternal();
        }

        public async Task<bool> Remove<TEntity>(TEntity entity) where TEntity : class
        {
            dbcontext.Set<TEntity>().Remove(entity);
            return await SaveInternal();
        }

        public async Task<bool> Remove<TEntity>(long id) where TEntity : class
        {
            var entity = await dbcontext.Set<TEntity>().FindAsync(id);
            if (entity == null) return false;
            dbcontext.Set<TEntity>().Remove(entity);
            return await SaveInternal();
        }

        public async Task<bool> RemoveRange<TEntity>(IEnumerable<TEntity> entities) where TEntity : class
        {
            dbcontext.Set<TEntity>().RemoveRange(entities);
            return await SaveInternal();
        }

        public async Task<bool> RemoveByCondition<TEntity>(Expression<Func<TEntity, bool>> query) where TEntity : class
        {
            // ExecuteDeleteAsync مستقیماً روی دیتابیس اعمال می‌شود و نیازی به SaveChanges ندارد
            await dbcontext.Set<TEntity>().Where(query).ExecuteDeleteAsync();
            return true;
        }

        #endregion

        #region Pagination

        public async Task<(IEnumerable<TResult> Data, int TotalPages)> GetPagination<TEntity, TResult, TKey>(int pageNumber, int rowSize, Expression<Func<TEntity, bool>> filter = null, Expression<Func<TEntity, TResult>> selector = null, Expression<Func<TEntity, TKey>> orderBy = null, bool isDescending = true) where TEntity : class
        {
            IQueryable<TEntity> query = dbcontext.Set<TEntity>().AsNoTracking();
            if (filter != null) query = query.Where(filter);

            var count = await query.CountAsync();
            int totalPages = (int)Math.Ceiling(count / (double)rowSize);

            if (orderBy != null)
                query = isDescending ? query.OrderByDescending(orderBy) : query.OrderBy(orderBy);

            int skip = (pageNumber - 1) * rowSize;

            var data = (selector != null)
                ? await query.Skip(skip).Take(rowSize).Select(selector).ToListAsync()
                : (IEnumerable<TResult>)await query.Skip(skip).Take(rowSize).ToListAsync();

            return (data, totalPages);
        }

        #endregion

        private async Task<bool> SaveInternal()
        {
            try
            {
                int status = await dbcontext.SaveChangesAsync();
                // پاک کردن تراکر برای جلوگیری از تداخل در درخواست‌های بعدی روی همین کانتکست
                dbcontext.ChangeTracker.Clear();
                return status >= 0;
            }
            catch (Exception ex)
            {
                // پیشنهاد: اینجا لاگ بگیرید تا بفهمید چرا Save شکست خورده (مثل خطای FK قبلی)
                return false;
            }
        }
    }
}