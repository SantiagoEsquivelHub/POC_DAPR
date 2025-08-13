namespace Shared.DTOs;

public class CreateQuoteRequest
{
    public string ProductId { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
}

public class QuoteDecisionRequest
{
    public string QuoteId { get; set; } = string.Empty;
    public string Decision { get; set; } = string.Empty; // "Approve" or "Reject"
    public string Reason { get; set; } = string.Empty;
}

public class ProcessQuoteWorkflowRequest
{
    public string ProductId { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
}
