public sealed class BlobQuantityResult
{
    public string FileName { get; set; } = string.Empty;
    public int? Quantity { get; set; }
}

public sealed class QuantityAggregationResult
{
    public int TotalFiles { get; set; }
    public int ProcessedFiles { get; set; }
    public int SkippedFiles { get; set; }
    public int? TotalQuantity { get; set; }

    public List<BlobQuantityResult> FileResults { get; set; } = [];
}