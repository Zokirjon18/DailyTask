using System.Linq.Expressions;
using DailyTask.Domain.Commons;

namespace DailyTask.DAL.Repositories
{
    public interface IRepository<TEntity> where TEntity : Auditable
    {
        TEntity Insert(TEntity entity);

        void Update(TEntity entity);

        /// <summary>
        /// Marks the entity as deleted. But does not delete the actual record from database
        /// </summary>
        /// <param name="entity"></param>
        void MarkAsDeleted(TEntity entity);

        /// <summary>
        /// Sets the entity object's state as deleted which ef core will delete the corresponding record from database table 
        /// when savechanges method is called
        /// </summary>
        /// <param name="entity"></param>
        void Remove(TEntity entity);

        Task<TEntity> SelectAsync(Expression<Func<TEntity, bool>> predicate, params string[] includes);

        IQueryable<TEntity> SelectAllAsQueryable(
            Expression<Func<TEntity, bool>> predicate = null,
            bool tracking = false,
            params string[] includes);
    }
}
