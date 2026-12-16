using System.Text.Json.Serialization;

public sealed class BlobQuantityRecord
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("quantity")]
    public int? Quantity { get; set; }
    [JsonPropertyName("transactionDate")]
    public DateOnly? TransactionDate { get; set; }
}