using System.Text.Json.Serialization;

public class Transaction
{
    [JsonPropertyName("transactionId")]
    public string TransactionId { get; set; } = "";
    [JsonPropertyName("stockSymbol")]
    public string StockSymbol { get; set; } = "";
    [JsonPropertyName("productName")]
    public string ProductName { get; set; } = "";
    [JsonPropertyName("transactionType")]
    public string TransactionType { get; set; } = "";
    [JsonPropertyName("quantity")]
    public int Quantity { get; set; }
    [JsonPropertyName("pricePerShare")]
    public decimal PricePerShare { get; set; }
    [JsonPropertyName("transactionDate")]
    public DateOnly TransactionDate { get; set; }
}