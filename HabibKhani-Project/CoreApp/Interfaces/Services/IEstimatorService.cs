using CoreApp.Common;
using CoreApp.DTOs;

namespace CoreApp.Interfaces.Services;

public interface IEstimatorService
{
    Task<List<EstimationOperationDto>> GetOperationsAsync(CancellationToken ct = default);
    Task<ServiceResult<EstimateResponseDto>> CalculateAsync(EstimateRequestDto request, int? userId, CancellationToken ct = default);
    Task<List<EstimationRecordDto>> GetUserHistoryAsync(int userId, CancellationToken ct = default);
    Task<ServiceResult> DeleteUserRecordAsync(int recordId, int userId, CancellationToken ct = default);
    Task<List<EstimationFormulaDto>> GetAllFormulasAsync(CancellationToken ct = default);
    Task<ServiceResult<EstimationFormulaDto>> UpdateFormulaAsync(int id, UpdateEstimationFormulaRequestDto request, CancellationToken ct = default);
}
