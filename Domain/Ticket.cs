namespace VinlotteriApi.Domain;

/// <summary>
/// Represents a lottery ticket with a unique number
/// </summary>
/// <param name="number">The unique ticket number</param>
public class Ticket(int number)
{
    /// <summary>
    /// The unique ticket number
    /// </summary>
    public int Number { get; init; } = number;
    
    /// <summary>
    /// The current owner of the ticket (null if not purchased)
    /// </summary>
    public string? Owner { get; set; }
    
    /// <summary>
    /// Indicates if this ticket has been drawn as a winner
    /// </summary>
    public bool IsDrawn { get; private set; }

    /// <summary>
    /// Reserves the ticket for a buyer
    /// </summary>
    /// <param name="buyer">Name of the buyer</param>
    /// <returns>True if reservation was successful, false if already owned</returns>
    public bool Reserve(string buyer)
    {
        if (Owner is not null) 
            return false;

        Owner = buyer;

        return true;
    }

    /// <summary>
    /// Marks the ticket as drawn
    /// </summary>
    /// <returns>True if draw was successful, false if already drawn</returns>
    public bool Draw()
    {
        if (IsDrawn) return false;
        IsDrawn = true;
        return true;
    }
}
