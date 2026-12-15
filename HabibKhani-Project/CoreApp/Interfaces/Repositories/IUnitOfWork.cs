namespace CoreApp.Interfaces.Repositories;

public interface IUnitOfWork
{
    IUserRepository Users { get; }
    ICategoryRepository Categories { get; }
    IProductRepository Products { get; }
    IOrderRepository Orders { get; }
    IEstimationRepository Estimations { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);

    Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<CancellationToken, Task<TResult>> action,
        Func<TResult, bool> shouldCommit,
        CancellationToken ct = default);
}
