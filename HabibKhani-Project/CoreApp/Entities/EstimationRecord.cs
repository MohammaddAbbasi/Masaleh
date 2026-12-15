namespace CoreApp.Entities;

public class EstimationRecord
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string ProjectTitle { get; set; } = string.Empty;
    public string OperationCode { get; set; } = string.Empty;
    public string OperationTitle { get; set; } = string.Empty;
    public string VariantLabel { get; set; } = string.Empty;
    public decimal AreaOrVolume { get; set; }
    public string InputUnit { get; set; } = "m2";
    public decimal? ThicknessCm { get; set; }
    public decimal WastePercent { get; set; }
    public decimal EstimatedTotalCost { get; set; }
    public string ResultJson { get; set; } = "[]";
    public DateTime CreatedAt { get; set; }

    public User User { get; set; } = null!;
}
