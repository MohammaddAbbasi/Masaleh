using CoreApp.Entities;
using CoreApp.Interfaces.Repositories;
using Database.Context;
using Microsoft.EntityFrameworkCore;

namespace Database.Repositories;

public class EstimationRepository : IEstimationRepository
{
    private readonly MasalehDbContext _context;

    public EstimationRepository(MasalehDbContext context)
    {
        _context = context;
    }

    public Task<List<EstimationFormula>> GetActiveFormulasAsync(CancellationToken ct = default)
    {
        return _context.EstimationFormulas
            .AsNoTracking()
            .Include(f => f.Product)
            .Where(f => f.IsActive)
            .OrderBy(f => f.Id)
            .ToListAsync(ct);
    }

    public Task<List<EstimationFormula>> GetAllFormulasAsync(CancellationToken ct = default)
    {
        return _context.EstimationFormulas
            .AsNoTracking()
            .Include(f => f.Product)
            .OrderBy(f => f.OperationCode)
            .ThenBy(f => f.VariantKey)
            .ThenBy(f => f.Id)
            .ToListAsync(ct);
    }

    public Task<List<EstimationFormula>> GetFormulasAsync(string operationCode, string variantKey, CancellationToken ct = default)
    {
        return _context.EstimationFormulas
            .AsNoTracking()
            .Include(f => f.Product)
            .Where(f => f.IsActive && f.OperationCode == operationCode && f.VariantKey == variantKey)
            .OrderBy(f => f.Id)
            .ToListAsync(ct);
    }

    public Task<EstimationFormula?> GetFormulaByIdForUpdateAsync(int id, CancellationToken ct = default)
    {
        return _context.EstimationFormulas.FirstOrDefaultAsync(f => f.Id == id, ct);
    }

    public Task<List<EstimationRecord>> GetRecordsByUserIdAsync(int userId, CancellationToken ct = default)
    {
        return _context.EstimationRecords
            .AsNoTracking()
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ThenByDescending(r => r.Id)
            .ToListAsync(ct);
    }

    public Task<EstimationRecord?> GetRecordByIdAsync(int id, CancellationToken ct = default)
    {
        return _context.EstimationRecords.FirstOrDefaultAsync(r => r.Id == id, ct);
    }

    public Task<int> CountRecordsAsync(CancellationToken ct = default)
    {
        return _context.EstimationRecords.CountAsync(ct);
    }

    public Task AddRecordAsync(EstimationRecord record, CancellationToken ct = default)
    {
        return _context.EstimationRecords.AddAsync(record, ct).AsTask();
    }

    public void RemoveRecord(EstimationRecord record)
    {
        _context.EstimationRecords.Remove(record);
    }
}
