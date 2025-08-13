namespace Shared.Models;

public class Order
{
    public string Id { get; set; } = string.Empty;
    public string QuoteId { get; set; } = string.Empty;
    public string ProductId { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Total { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string Status { get; set; } = "Created"; // "Created", "Processing", "Completed", "Cancelled"
}
