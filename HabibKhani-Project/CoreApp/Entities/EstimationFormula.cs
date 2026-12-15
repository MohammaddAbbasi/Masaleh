namespace CoreApp.Entities;

public class EstimationFormula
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
    public decimal DefaultWastePercent { get; set; } = 5m;
    public int? ProductId { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;

    public Product? Product { get; set; }
}
