namespace Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IDataRepository<T> GetRepository<T>() where T : class;
    Task<int> SaveAsync(CancellationToken cancellationToken = default);
}