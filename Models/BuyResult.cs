namespace VinlotteriApi.Models;

/// <summary>
/// Request to purchase lottery tickets
/// </summary>
/// <param name="BuyerName">Name of the buyer (optional, defaults to "Anon")</param>
/// <param name="TicketNumbers">List of ticket numbers to purchase</param>
public record BuyRequest(string? BuyerName, List<int>? TicketNumbers);

/// <summary>
/// Request to draw lottery winners
/// </summary>
/// <param name="Count">Number of winners to draw (default: 1)</param>
/// <param name="DrawFromReserved">Whether to skip reserved tickets (default: true)</param>
public record DrawRequest(int Count = 1, bool DrawFromReserved = true);

/// <summary>
/// Result of a ticket purchase operation
/// </summary>
public class BuyResult
{
    /// <summary>
    /// Indicates if the purchase was successful
    /// </summary>
    public bool Success { get; init; }
    
    /// <summary>
    /// Message describing the result
    /// </summary>
    public string? Message { get; init; }
    
    /// <summary>
    /// List of successfully purchased ticket numbers
    /// </summary>
    public List<int> Purchased { get; init; } = new();
    
    /// <summary>
    /// List of ticket numbers that couldn't be purchased due to conflicts
    /// </summary>
    public List<int> Conflicts { get; init; } = new();
}
