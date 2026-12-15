using Api.Extensions;
using CoreApp.Common;
using CoreApp.DTOs;
using CoreApp.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EstimatorController : ControllerBase
{
    private readonly IEstimatorService _estimatorService;

    public EstimatorController(IEstimatorService estimatorService)
    {
        _estimatorService = estimatorService;
    }

    [HttpGet("operations")]
    [AllowAnonymous]
    public async Task<ActionResult<List<EstimationOperationDto>>> GetOperations(CancellationToken ct)
    {
        List<EstimationOperationDto> operations = await _estimatorService.GetOperationsAsync(ct);
        return Ok(operations);
    }

    [HttpPost("calculate")]
    [AllowAnonymous]
    public async Task<IActionResult> Calculate([FromBody] EstimateRequestDto request, CancellationToken ct)
    {
        int? userId = User.GetUserId();
        ServiceResult<EstimateResponseDto> result = await _estimatorService.CalculateAsync(request, userId, ct);
        return this.ToActionResult(result);
    }

    [HttpGet("history")]
    [Authorize]
    public async Task<ActionResult<List<EstimationRecordDto>>> GetHistory(CancellationToken ct)
    {
        int? userId = User.GetUserId();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        List<EstimationRecordDto> history = await _estimatorService.GetUserHistoryAsync(userId.Value, ct);
        return Ok(history);
    }

    [HttpDelete("history/{id:int}")]
    [Authorize]
    public async Task<IActionResult> DeleteHistory(int id, CancellationToken ct)
    {
        int? userId = User.GetUserId();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        ServiceResult result = await _estimatorService.DeleteUserRecordAsync(id, userId.Value, ct);
        return this.ToActionResult(result);
    }

    [HttpGet("formulas")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<EstimationFormulaDto>>> GetFormulas(CancellationToken ct)
    {
        List<EstimationFormulaDto> formulas = await _estimatorService.GetAllFormulasAsync(ct);
        return Ok(formulas);
    }

    [HttpPut("formulas/{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateFormula(int id, [FromBody] UpdateEstimationFormulaRequestDto request, CancellationToken ct)
    {
        ServiceResult<EstimationFormulaDto> result = await _estimatorService.UpdateFormulaAsync(id, request, ct);
        return this.ToActionResult(result);
    }
}
