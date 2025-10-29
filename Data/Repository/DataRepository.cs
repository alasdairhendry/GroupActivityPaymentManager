using System.Linq.Expressions;
using Domain.Interfaces;
using Domain.Models.Dtos.Objects;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories;

public class DataRepository<TEntity> : IDataRepository<TEntity> where TEntity : class
{
    private ApplicationDbContext _context;
    private DbSet<TEntity> _dbSet;

    public DataRepository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<TEntity>();
    }

    public async Task<TEntity?> GetAsync(Guid? id)
    {
        if (id is null)
            return default;

        return await _dbSet.FindAsync(id);
    }

    public async Task<List<TEntity>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public async Task<int> GetCountAsync(Expression<Func<TEntity, bool>>? filter = null)
    {
        IQueryable<TEntity> query = _dbSet;

        if (filter != null)
        {
            query = query.Where(filter);
        }

        return await query.CountAsync();
    }

    public async Task<IEnumerable<TEntity>> QueryAsync(Expression<Func<TEntity, bool>>? filter = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null, int offset = 0, int limit = 0, string includeProperties = "")
    {
        IQueryable<TEntity> query = _dbSet;

        if (filter != null)
            query = query.Where(filter);

        if (offset > 0)
            query = query.Skip(offset);

        if (limit > 0)
            query = query.Take(limit);

        foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            query = query.Include(includeProperty.Trim());

        if (orderBy != null)
        {
            return await orderBy(query).ToListAsync();
        }
        else
        {
            return await query.ToListAsync();
        }
    }
    
    public async Task<IEnumerable<TEntity>> SelectAsync(Expression<Func<TEntity, int, TEntity>>? select = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null, int offset = 0, int limit = 0, string includeProperties = "")
    {
        IQueryable<TEntity> query = _dbSet;

        if (select != null)
        {
            query = query.Select(select);
        }

        if (offset > 0)
            query = query.Skip(offset);

        if (limit > 0)
            query = query.Take(limit);

        foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            query = query.Include(includeProperty.Trim());

        if (orderBy != null)
        {
            return await orderBy(query).ToListAsync();
        }
        else
        {
            return await query.ToListAsync();
        }
    }

    public async Task<QueryFilterResponse<TEntity>> SearchAsync(QueryFilter queryFilter, Expression<Func<TEntity, bool>>? filter = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>?>? orderBy = null, string includeProperties = "")
    {
        var queryFilterResponse = new QueryFilterResponse<TEntity>(queryFilter);

        IQueryable<TEntity> query = _dbSet;

        if (filter != null)
            query = query.Where(filter);

        queryFilterResponse.Total = query.Count();
        queryFilterResponse.HasMore = queryFilter.Offset + queryFilter.Take < queryFilterResponse.Total;
        queryFilterResponse.Pages = (int)Math.Ceiling((float)queryFilterResponse.Total / (float)queryFilter.Take);

        if (queryFilter.Offset > 0)
            query = query.Skip(queryFilter.Offset);

        if (queryFilter.Take > 0)
            query = query.Take(queryFilter.Take);

        foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            query = query.Include(includeProperty.Trim());

        List<TEntity> queryResult;

        if (orderBy != null)
        {
            var orderResult = orderBy(query);

            if (orderResult is null)
                queryResult = await query.ToListAsync();
            else
                queryResult = await orderResult.ToListAsync();
        }
        else
        {
            queryResult = await query.ToListAsync();
        }

        queryFilterResponse.Items = queryResult;
        return queryFilterResponse;
    }

    public async Task<TEntity?> QueryAsSingleAsync(Expression<Func<TEntity, bool>>? filter = null, string includeProperties = "")
    {
        IQueryable<TEntity> query = _dbSet;

        if (filter != null)
        {
            query = query.Where(filter);
        }

        foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
        {
            query = query.Include(includeProperty);
        }

        return await query.FirstOrDefaultAsync();
    }

    public async Task InsertAsync(TEntity entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public void Update(TEntity entity)
    {
        _dbSet.Attach(entity);
        _context.Entry(entity).State = EntityState.Modified;
    }

    public virtual void Delete(TEntity entityToDelete)
    {
        if (_context.Entry(entityToDelete).State == EntityState.Detached)
        {
            _dbSet.Attach(entityToDelete);
        }

        _dbSet.Remove(entityToDelete);
    }
    
    public virtual void DeleteRange(IEnumerable<TEntity> entities)
    {
        foreach (var entity in entities)
        {
            if (_context.Entry(entity).State == EntityState.Detached)
            {
                _dbSet.Attach(entity);
            }
        }

        _dbSet.RemoveRange(entities);
    }

    public virtual async Task DeleteAsync(object? id)
    {
        TEntity? entityToDelete = await _dbSet.FindAsync(id);

        if (entityToDelete != null)
            Delete(entityToDelete);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}