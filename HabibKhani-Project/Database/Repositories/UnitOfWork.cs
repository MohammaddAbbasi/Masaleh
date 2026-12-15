using CoreApp.Interfaces.Repositories;
using Database.Context;
using Microsoft.EntityFrameworkCore.Storage;

namespace Database.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly MasalehDbContext _context;

    public UnitOfWork(MasalehDbContext context)
    {
        _context = context;
        Users = new UserRepository(context);
        Categories = new CategoryRepository(context);
        Products = new ProductRepository(context);
        Orders = new OrderRepository(context);
        Estimations = new EstimationRepository(context);
    }

    public IUserRepository Users { get; }
    public ICategoryRepository Categories { get; }
    public IProductRepository Products { get; }
    public IOrderRepository Orders { get; }
    public IEstimationRepository Estimations { get; }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return _context.SaveChangesAsync(ct);
    }

    public async Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<CancellationToken, Task<TResult>> action,
        Func<TResult, bool> shouldCommit,
        CancellationToken ct = default)
    {
        await using IDbContextTransaction transaction = await _context.Database.BeginTransactionAsync(ct);
        try
        {
            TResult result = await action(ct);
            if (shouldCommit(result))
            {
                await transaction.CommitAsync(ct);
            }
            else
            {
                await transaction.RollbackAsync(ct);
            }

            return result;
        }
        catch
        {
            await transaction.RollbackAsync(ct);
            throw;
        }
    }
}
