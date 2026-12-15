using System.ComponentModel.DataAnnotations;

namespace CoreApp.DTOs;

public class EstimationVariantDto
{
    public string VariantKey { get; set; } = string.Empty;
    public string VariantLabel { get; set; } = string.Empty;
    public decimal DefaultWastePercent { get; set; }
}

public class EstimationOperationDto
{
    public string OperationCode { get; set; } = string.Empty;
    public string OperationTitle { get; set; } = string.Empty;
    public string BaseInputUnit { get; set; } = "m2";
    public bool ScalesWithThickness { get; set; }
    public decimal? DefaultThicknessCm { get; set; }
    public decimal DefaultWastePercent { get; set; }
    public bool SupportsRebarOption { get; set; }
    public List<EstimationVariantDto> Variants { get; set; } = new();
}

public class EstimateRequestDto
{
    [StringLength(200)]
    public string? ProjectTitle { get; set; }

    [Required(ErrorMessage = "انتخاب نوع عملیات ساختمانی الزامی است.")]
    public string OperationCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "انتخاب زیرنوع عملیات الزامی است.")]
    public string VariantKey { get; set; } = string.Empty;

    [Range(0.1, 1_000_000, ErrorMessage = "مقدار متراژ یا حجم باید بزرگ‌تر از صفر باشد.")]
    public decimal AreaOrVolume { get; set; }

    /// <summary>
    /// Optional thickness in cm. Used for thickness-scaled operations (plaster/render)
    /// and optionally for concrete when computing volume from area (m2 * cm / 100).
    /// </summary>
    [Range(0.1, 1000)]
    public decimal? ThicknessCm { get; set; }

    /// <summary>
    /// For concrete (m3): if true, AreaOrVolume is treated as surface area (m2)
    /// and multiplied by ThicknessCm / 100 to obtain volume in m3.
    /// </summary>
    public bool CalculateVolumeFromArea { get; set; }

    [Range(0, 50, ErrorMessage = "درصد پرت باید بین ۰ تا ۵۰ درصد باشد.")]
    public decimal? WastePercent { get; set; }

    public bool IncludeRebar { get; set; }

    public bool SaveToHistory { get; set; }
}

public class EstimatedMaterialItemDto
{
    public string MaterialName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal NetQuantity { get; set; }
    public decimal QuantityWithWaste { get; set; }
    public int RecommendedOrderQuantity { get; set; }
    public int? ProductId { get; set; }
    public string? ProductName { get; set; }
    public decimal? UnitPrice { get; set; }
    public int? AvailableStock { get; set; }
    public decimal? EstimatedCost { get; set; }
    public string? Notes { get; set; }
}

public class EstimateResponseDto
{
    public int? SavedRecordId { get; set; }
    public string ProjectTitle { get; set; } = string.Empty;
    public string OperationCode { get; set; } = string.Empty;
    public string OperationTitle { get; set; } = string.Empty;
    public string VariantLabel { get; set; } = string.Empty;
    public decimal InputQuantity { get; set; }
    public string InputUnit { get; set; } = "m2";
    public decimal EffectiveQuantity { get; set; }
    public decimal? ThicknessCm { get; set; }
    public decimal WastePercent { get; set; }
    public decimal EstimatedTotalCost { get; set; }
    public List<EstimatedMaterialItemDto> Materials { get; set; } = new();
    public string Disclaimer { get; set; } = "اعداد محاسبه‌شده برآورد مهندسی تقریبی بر اساس ضرایب متداول اجرایی هستند؛ پیش از خرید نهایی با مهندس ناظر یا مجری پروژه هماهنگ کنید.";
}

public class EstimationRecordDto
{
    public int Id { get; set; }
    public string ProjectTitle { get; set; } = string.Empty;
    public string OperationCode { get; set; } = string.Empty;
    public string OperationTitle { get; set; } = string.Empty;
    public string VariantLabel { get; set; } = string.Empty;
    public decimal AreaOrVolume { get; set; }
    public string InputUnit { get; set; } = "m2";
    public decimal? ThicknessCm { get; set; }
    public decimal WastePercent { get; set; }
    public decimal EstimatedTotalCost { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<EstimatedMaterialItemDto> Materials { get; set; } = new();
}

public class EstimationFormulaDto
{
    public int Id { get; set; }
    public string OperationCode { get; set; } = string.Empty;
    public string OperationTitle { get; set; } = string.Empty;
    public string VariantKey { get; set; } = string.Empty;
    public string VariantLabel { get; set; } = string.Empty;
    public string MaterialName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal QuantityPerUnit { get; set; }
    public string BaseInputUnit { get; set; } = "m2";
    public bool ScalesWithThickness { get; set; }
    public decimal DefaultWastePercent { get; set; }
    public int? ProductId { get; set; }
    public string? ProductName { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; }
}

public class UpdateEstimationFormulaRequestDto
{
    [Required]
    [StringLength(150)]
    public string MaterialName { get; set; } = string.Empty;

    [Required]
    [StringLength(60)]
    public string Unit { get; set; } = string.Empty;

    [Range(0.0001, 100_000, ErrorMessage = "ضریب مصرف باید بزرگ‌تر از صفر باشد.")]
    public decimal QuantityPerUnit { get; set; }

    [Range(0, 50)]
    public decimal DefaultWastePercent { get; set; }

    public int? ProductId { get; set; }

    [StringLength(300)]
    public string? Notes { get; set; }

    public bool IsActive { get; set; } = true;
}
