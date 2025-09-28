using VinlotteriApi.Domain;

namespace VinlotteriApi.Infrastructure;

/// <summary>
/// Interface for lottery ticket repository
/// </summary>
public interface ILotteryRepository
{
    /// <summary>
    /// Get all tickets
    /// </summary>
    /// <returns></returns>
    IReadOnlyCollection<Ticket> GetAll();

    /// <summary>
    /// Get a ticket by its number
    /// </summary>
    /// <param name="number"></param>
    /// <returns></returns>
    Ticket? GetByNumber(int number);


    /// <summary>
    /// Save changes to a ticket
    /// </summary>
    /// <param name="ticket"></param>
    void Save(Ticket ticket);
}

/// <summary>
/// In-memory implementation of the lottery ticket repository
/// </summary>
public class InMemoryLotteryRepository : ILotteryRepository
{
    private readonly Dictionary<int, Ticket> tickets;

    /// <summary>
    /// Initializes a new instance of the InMemoryLotteryRepository with 100 tickets
    /// </summary>
    public InMemoryLotteryRepository()
    {
        this.tickets = Enumerable.Range(1, 100)
                          .ToDictionary(i => i, i => new Ticket(i));
    }

    /// <summary>
    /// Get all tickets
    /// </summary>
    /// <returns></returns>
    public IReadOnlyCollection<Ticket> GetAll() => this.tickets.Values;

    /// <summary>
    /// Get a ticket by its number
    /// </summary>
    /// <param name="number"></param>
    /// <returns></returns>
    public Ticket? GetByNumber(int number) => this.tickets.TryGetValue(number, out var ticket) ? ticket : null;

    /// <summary>
    /// Save changes to a ticket
    /// </summary>
    /// <param name="ticket"></param>
    public void Save(Ticket ticket) => this.tickets[ticket.Number] = ticket;
}
