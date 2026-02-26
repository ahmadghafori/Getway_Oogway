using System.Linq.Expressions;

namespace Domain.Interfaces
{
    public interface IRepositoryOfWork
    {
        #region Queries & Projection

        // پشتیبانی از کوئری‌های پیچیده و تبدیل به DTO (Projection)
        Task<IEnumerable<TResult>> FindQueryable<TEntity, TResult>(Expression<Func<TEntity, bool>> filter = null,Expression<Func<TEntity, TResult>> selector = null) where TEntity : class;

        Task<TEntity> GetById<TEntity>(long id) where TEntity : class;

        Task<TEntity> GetById<TEntity>(int id) where TEntity : class;

        Task<IEnumerable<TEntity>> GetAll<TEntity>() where TEntity : class;

        Task<bool> Existence<TEntity>(long id) where TEntity : class;

        Task<bool> Existence<TEntity>(Expression<Func<TEntity, bool>> query) where TEntity : class;

        #endregion

        #region Counting & Aggregation

        Task<int> Count<TEntity>() where TEntity : class;

        Task<int> Count<TEntity>(Expression<Func<TEntity, bool>> query) where TEntity : class;

        Task<int> SumInt<TEntity>(Expression<Func<TEntity, int>> selector) where TEntity : class;

        Task<decimal> SumDecimal<TEntity>(Expression<Func<TEntity, decimal>> selector) where TEntity : class;

        #endregion

        #region Commands (Add, Update, Delete)

        Task<bool> Add<TEntity>(TEntity entity) where TEntity : class;

        Task<bool> AddRange<TEntity>(IEnumerable<TEntity> entities) where TEntity : class;

        Task<bool> Update<TEntity>(TEntity entity) where TEntity : class;

        Task<bool> Remove<TEntity>(TEntity entity) where TEntity : class;

        Task<bool> Remove<TEntity>(long id) where TEntity : class;

        Task<bool> RemoveRange<TEntity>(IEnumerable<TEntity> entities) where TEntity : class;

        // حذف سریع بدون لود کردن در حافظه
        Task<bool> RemoveByCondition<TEntity>(Expression<Func<TEntity, bool>> query) where TEntity : class;

        #endregion

        #region Pagination

        // متد پیشرفته صفحه‌بندی با خروجی Tuple شامل دیتا و تعداد صفحات
        Task<(IEnumerable<TResult> Data, int TotalPages)> GetPagination<TEntity, TResult, TKey>(
            int pageNumber,
            int rowSize,
            Expression<Func<TEntity, bool>> filter = null,
            Expression<Func<TEntity, TResult>> selector = null,
            Expression<Func<TEntity, TKey>> orderBy = null,
            bool isDescending = true) where TEntity : class;

        #endregion
    }
}
