using System.Linq.Expressions;
using Domain.Models.Dtos.Objects;

namespace Domain.Interfaces;

public interface IDataRepository<TEntity> where TEntity : class
{
    Task<TEntity?> GetAsync(Guid? id);
    Task<List<TEntity>> GetAllAsync();
    Task<int> GetCountAsync(Expression<Func<TEntity, bool>>? filter = null);

    Task<IEnumerable<TEntity>> QueryAsync(Expression<Func<TEntity, bool>>? filter = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null, int offset = 0, int limit = 0, string includeProperties = "");
    Task<QueryFilterResponse<TEntity>> SearchAsync(QueryFilter queryFilter, Expression<Func<TEntity, bool>>? filter = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>?>? orderBy = null, string includeProperties = "");
    Task<TEntity?> QueryAsSingleAsync(Expression<Func<TEntity, bool>>? filter = null, string includeProperties = "");

    Task InsertAsync(TEntity entity);
    
    void Update(TEntity entity);

    void Delete(TEntity entity);
    Task DeleteAsync(object? id);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    void DeleteRange(IEnumerable<TEntity> entities);
    Task<IEnumerable<TEntity>> SelectAsync(Expression<Func<TEntity, int, TEntity>>? select = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null, int offset = 0, int limit = 0, string includeProperties = "");
}