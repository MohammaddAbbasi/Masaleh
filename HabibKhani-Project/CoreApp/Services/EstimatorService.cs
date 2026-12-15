using System.Text.Json;
using CoreApp.Common;
using CoreApp.DTOs;
using CoreApp.Entities;
using CoreApp.Interfaces.Repositories;
using CoreApp.Interfaces.Services;

namespace CoreApp.Services;

public class EstimatorService : IEstimatorService
{
    private const string Rebar14Sku = "STL-RB14";
    private const decimal RebarKgPerCubicMeter = 95m;
    private const decimal Rebar14KgPerBar = 14.5m;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly IUnitOfWork _unitOfWork;

    public EstimatorService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<EstimationOperationDto>> GetOperationsAsync(CancellationToken ct = default)
    {
        List<EstimationFormula> formulas = await _unitOfWork.Estimations.GetActiveFormulasAsync(ct);

        List<EstimationOperationDto> operations = new();

        foreach (IGrouping<string, EstimationFormula> opGroup in formulas.GroupBy(f => f.OperationCode))
        {
            EstimationFormula first = opGroup.First();
            List<EstimationVariantDto> variants = opGroup
                .GroupBy(f => f.VariantKey)
                .Select(vg => new EstimationVariantDto
                {
                    VariantKey = vg.Key,
                    VariantLabel = vg.First().VariantLabel,
                    DefaultWastePercent = vg.First().DefaultWastePercent
                })
                .ToList();

            decimal? defaultThickness = first.OperationCode switch
            {
                "plaster" => 3.0m,
                "cement_render" => 2.5m,
                "concrete" => 20.0m,
                _ => null
            };

            operations.Add(new EstimationOperationDto
            {
                OperationCode = first.OperationCode,
                OperationTitle = first.OperationTitle,
                BaseInputUnit = first.BaseInputUnit,
                ScalesWithThickness = first.ScalesWithThickness,
                DefaultThicknessCm = defaultThickness,
                DefaultWastePercent = first.DefaultWastePercent,
                SupportsRebarOption = string.Equals(first.OperationCode, "concrete", StringComparison.OrdinalIgnoreCase),
                Variants = variants
            });
        }

        return operations;
    }

    public async Task<ServiceResult<EstimateResponseDto>> CalculateAsync(EstimateRequestDto request, int? userId, CancellationToken ct = default)
    {
        string opCode = request.OperationCode.Trim().ToLowerInvariant();
        string variantKey = request.VariantKey.Trim().ToLowerInvariant();

        List<EstimationFormula> formulas = await _unitOfWork.Estimations.GetFormulasAsync(opCode, variantKey, ct);
        if (formulas.Count == 0)
        {
            return ServiceResult<EstimateResponseDto>.NotFound("فرمولی برای عملیات و زیرنوع انتخاب‌شده یافت نشد.");
        }

        EstimationFormula sample = formulas[0];
        decimal wastePercent = request.WastePercent ?? sample.DefaultWastePercent;
        decimal wasteMultiplier = 1m + (wastePercent / 100m);

        decimal effectiveQuantity = request.AreaOrVolume;
        decimal? appliedThickness = request.ThicknessCm;
        string displayInputUnit = sample.BaseInputUnit;

        if (sample.ScalesWithThickness)
        {
            decimal thickness = request.ThicknessCm ?? (opCode == "plaster" ? 3.0m : 2.5m);
            if (thickness <= 0)
            {
                return ServiceResult<EstimateResponseDto>.Fail("ضخامت لایه باید بزرگ‌تر از صفر باشد.");
            }

            appliedThickness = thickness;
            effectiveQuantity = request.AreaOrVolume * thickness;
        }
        else if (string.Equals(sample.BaseInputUnit, "m3", StringComparison.OrdinalIgnoreCase) && request.CalculateVolumeFromArea)
        {
            decimal thickness = request.ThicknessCm ?? 20m;
            if (thickness <= 0)
            {
                return ServiceResult<EstimateResponseDto>.Fail("ضخامت بتن (سانتی‌متر) باید بزرگ‌تر از صفر باشد.");
            }

            appliedThickness = thickness;
            effectiveQuantity = Math.Round(request.AreaOrVolume * (thickness / 100m), 3, MidpointRounding.AwayFromZero);
            displayInputUnit = "m2";
        }

        List<EstimatedMaterialItemDto> items = new();
        decimal totalCost = 0m;

        foreach (EstimationFormula formula in formulas)
        {
            decimal net = Math.Round(formula.QuantityPerUnit * effectiveQuantity, 2, MidpointRounding.AwayFromZero);
            decimal withWaste = Math.Round(net * wasteMultiplier, 2, MidpointRounding.AwayFromZero);
            int recommended = Math.Max(1, (int)Math.Ceiling(withWaste));

            Product? linkedProduct = formula.Product is { IsActive: true } ? formula.Product : null;
            decimal? unitPrice = linkedProduct?.Price;
            decimal? estimatedCost = unitPrice.HasValue ? unitPrice.Value * recommended : null;

            if (estimatedCost.HasValue)
            {
                totalCost += estimatedCost.Value;
            }

            items.Add(new EstimatedMaterialItemDto
            {
                MaterialName = formula.MaterialName,
                Unit = formula.Unit,
                NetQuantity = net,
                QuantityWithWaste = withWaste,
                RecommendedOrderQuantity = recommended,
                ProductId = linkedProduct?.Id,
                ProductName = linkedProduct?.Name,
                UnitPrice = unitPrice,
                AvailableStock = linkedProduct?.StockQuantity,
                EstimatedCost = estimatedCost,
                Notes = formula.Notes
            });
        }

        // Optional water estimate & approximate rebar for concrete
        if (opCode == "concrete")
        {
            decimal waterLiters = Math.Round(effectiveQuantity * 185m, 0, MidpointRounding.AwayFromZero);
            items.Add(new EstimatedMaterialItemDto
            {
                MaterialName = "آب مصرفی اختلاط (تقریبی)",
                Unit = "لیتر",
                NetQuantity = waterLiters,
                QuantityWithWaste = waterLiters,
                RecommendedOrderQuantity = (int)Math.Ceiling(waterLiters),
                Notes = "بر اساس نسبت آب به سیمان متداول حدود ۰.۵"
            });

            if (request.IncludeRebar)
            {
                decimal totalRebarKg = effectiveQuantity * RebarKgPerCubicMeter;
                decimal netBars = Math.Round(totalRebarKg / Rebar14KgPerBar, 2, MidpointRounding.AwayFromZero);
                decimal barsWithWaste = Math.Round(netBars * wasteMultiplier, 2, MidpointRounding.AwayFromZero);
                int recommendedBars = Math.Max(1, (int)Math.Ceiling(barsWithWaste));

                Product? rebarProduct = await _unitOfWork.Products.GetBySkuAsync(Rebar14Sku, ct);
                if (rebarProduct is { IsActive: false })
                {
                    rebarProduct = null;
                }

                decimal? rebarCost = rebarProduct is not null ? rebarProduct.Price * recommendedBars : null;
                if (rebarCost.HasValue)
                {
                    totalCost += rebarCost.Value;
                }

                items.Add(new EstimatedMaterialItemDto
                {
                    MaterialName = "میلگرد آجدار ۱۴ (تقریب بتن مسلح)",
                    Unit = "شاخه ۱۲ متری",
                    NetQuantity = netBars,
                    QuantityWithWaste = barsWithWaste,
                    RecommendedOrderQuantity = recommendedBars,
                    ProductId = rebarProduct?.Id,
                    ProductName = rebarProduct?.Name,
                    UnitPrice = rebarProduct?.Price,
                    AvailableStock = rebarProduct?.StockQuantity,
                    EstimatedCost = rebarCost,
                    Notes = "تخمین عمومی بر مبنای ۹۵ کیلوگرم میلگرد در هر مترمکعب (معادل ~۱۴.۵ کیلوگرم هر شاخه ۱۴)"
                });
            }
        }

        string projectTitle = string.IsNullOrWhiteSpace(request.ProjectTitle)
            ? $"{sample.OperationTitle} - {sample.VariantLabel}"
            : request.ProjectTitle.Trim();

        int? savedRecordId = null;
        if (request.SaveToHistory && userId.HasValue)
        {
            EstimationRecord record = new()
            {
                UserId = userId.Value,
                ProjectTitle = projectTitle,
                OperationCode = sample.OperationCode,
                OperationTitle = sample.OperationTitle,
                VariantLabel = sample.VariantLabel,
                AreaOrVolume = request.AreaOrVolume,
                InputUnit = displayInputUnit,
                ThicknessCm = appliedThickness,
                WastePercent = wastePercent,
                EstimatedTotalCost = totalCost,
                ResultJson = JsonSerializer.Serialize(items, JsonOptions),
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Estimations.AddRecordAsync(record, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            savedRecordId = record.Id;
        }

        return ServiceResult<EstimateResponseDto>.Ok(new EstimateResponseDto
        {
            SavedRecordId = savedRecordId,
            ProjectTitle = projectTitle,
            OperationCode = sample.OperationCode,
            OperationTitle = sample.OperationTitle,
            VariantLabel = sample.VariantLabel,
            InputQuantity = request.AreaOrVolume,
            InputUnit = displayInputUnit,
            EffectiveQuantity = sample.ScalesWithThickness ? request.AreaOrVolume : effectiveQuantity,
            ThicknessCm = appliedThickness,
            WastePercent = wastePercent,
            EstimatedTotalCost = totalCost,
            Materials = items
        });
    }

    public async Task<List<EstimationRecordDto>> GetUserHistoryAsync(int userId, CancellationToken ct = default)
    {
        List<EstimationRecord> records = await _unitOfWork.Estimations.GetRecordsByUserIdAsync(userId, ct);
        return records.Select(r => new EstimationRecordDto
        {
            Id = r.Id,
            ProjectTitle = r.ProjectTitle,
            OperationCode = r.OperationCode,
            OperationTitle = r.OperationTitle,
            VariantLabel = r.VariantLabel,
            AreaOrVolume = r.AreaOrVolume,
            InputUnit = r.InputUnit,
            ThicknessCm = r.ThicknessCm,
            WastePercent = r.WastePercent,
            EstimatedTotalCost = r.EstimatedTotalCost,
            CreatedAt = r.CreatedAt,
            Materials = DeserializeMaterials(r.ResultJson)
        }).ToList();
    }

    public async Task<ServiceResult> DeleteUserRecordAsync(int recordId, int userId, CancellationToken ct = default)
    {
        EstimationRecord? record = await _unitOfWork.Estimations.GetRecordByIdAsync(recordId, ct);
        if (record is null)
        {
            return ServiceResult.NotFound("سابقه برآورد یافت نشد.");
        }

        if (record.UserId != userId)
        {
            return ServiceResult.Forbidden("شما اجازه حذف این سابقه را ندارید.");
        }

        _unitOfWork.Estimations.RemoveRecord(record);
        await _unitOfWork.SaveChangesAsync(ct);

        return ServiceResult.Ok("سابقه برآورد با موفقیت حذف شد.");
    }

    public async Task<List<EstimationFormulaDto>> GetAllFormulasAsync(CancellationToken ct = default)
    {
        List<EstimationFormula> formulas = await _unitOfWork.Estimations.GetAllFormulasAsync(ct);
        return formulas.Select(EntityMapper.ToFormulaDto).ToList();
    }

    public async Task<ServiceResult<EstimationFormulaDto>> UpdateFormulaAsync(int id, UpdateEstimationFormulaRequestDto request, CancellationToken ct = default)
    {
        EstimationFormula? formula = await _unitOfWork.Estimations.GetFormulaByIdForUpdateAsync(id, ct);
        if (formula is null)
        {
            return ServiceResult<EstimationFormulaDto>.NotFound("فرمول مورد نظر یافت نشد.");
        }

        if (request.ProductId.HasValue)
        {
            Product? product = await _unitOfWork.Products.GetByIdWithDetailsAsync(request.ProductId.Value, ct);
            if (product is null)
            {
                return ServiceResult<EstimationFormulaDto>.Fail("محصول متصل‌شده یافت نشد.");
            }
        }

        formula.MaterialName = request.MaterialName.Trim();
        formula.Unit = request.Unit.Trim();
        formula.QuantityPerUnit = request.QuantityPerUnit;
        formula.DefaultWastePercent = request.DefaultWastePercent;
        formula.ProductId = request.ProductId;
        formula.Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
        formula.IsActive = request.IsActive;

        await _unitOfWork.SaveChangesAsync(ct);

        List<EstimationFormula> all = await _unitOfWork.Estimations.GetAllFormulasAsync(ct);
        EstimationFormula? refreshed = all.FirstOrDefault(f => f.Id == id);
        return ServiceResult<EstimationFormulaDto>.Ok(
            EntityMapper.ToFormulaDto(refreshed ?? formula),
            "ضریب برآورد با موفقیت به‌روزرسانی شد.");
    }

    private static List<EstimatedMaterialItemDto> DeserializeMaterials(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<List<EstimatedMaterialItemDto>>(json, JsonOptions) ?? new();
        }
        catch (JsonException)
        {
            return new();
        }
    }
}
