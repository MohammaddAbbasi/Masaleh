using CoreApp.Entities;

namespace CoreApp.Interfaces.Repositories;

public interface IEstimationRepository
{
    Task<List<EstimationFormula>> GetActiveFormulasAsync(CancellationToken ct = default);
    Task<List<EstimationFormula>> GetAllFormulasAsync(CancellationToken ct = default);
    Task<List<EstimationFormula>> GetFormulasAsync(string operationCode, string variantKey, CancellationToken ct = default);
    Task<EstimationFormula?> GetFormulaByIdForUpdateAsync(int id, CancellationToken ct = default);
    Task<List<EstimationRecord>> GetRecordsByUserIdAsync(int userId, CancellationToken ct = default);
    Task<EstimationRecord?> GetRecordByIdAsync(int id, CancellationToken ct = default);
    Task<int> CountRecordsAsync(CancellationToken ct = default);
    Task AddRecordAsync(EstimationRecord record, CancellationToken ct = default);
    void RemoveRecord(EstimationRecord record);
}
