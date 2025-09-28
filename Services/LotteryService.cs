using VinlotteriApi.Infrastructure;
using VinlotteriApi.Models;

namespace VinlotteriApi.Services;

/// <summary>
/// Interface for lottery service
/// </summary>
public interface ILotteryService
{
	/// <summary>
	/// Get current lottery status including total, sold, and free tickets.
	/// </summary>
	/// <returns></returns>
	object GetStatus();

	/// <summary>
	/// Purchase tickets for a buyer. Returns details on success and conflicts.
	/// </summary>
	/// <param name="buyer"></param>
	/// <param name="ticketNumbers"></param>
	/// <returns></returns>
	BuyResult PurchaseTickets(string buyer, IEnumerable<int> ticketNumbers);

	/// <summary>
	/// Draw a number of winners from the pool of tickets.
	/// </summary>
	/// <param name="count"></param>
	/// <param name="drawFromReserved"></param>
	/// <returns></returns>
	IEnumerable<object> DrawWinners(int count, bool drawFromReserved);
}

/// <summary>
/// Lottery service implementation
/// </summary>
/// <param name="repository"></param>
public class LotteryService(ILotteryRepository repository) : ILotteryService
{
    private readonly Random rng = new();


	/// <summary>
	/// Get current lottery status including total, sold, and free tickets.
	/// </summary>
	/// <returns></returns>
	public object GetStatus()
    {
        var tickets = repository.GetAll();
        var sold = tickets.Count(l => l.Owner != null);
        var free = tickets.Count - sold;

        return new
        {
            totalTickets = tickets.Count,
            sold,
            free,
            soldTickets = tickets.Where(l => l.Owner != null)
                           .Select(l => new { l.Number, l.Owner })
                           .OrderBy(x => x.Number)
        };
    }

	/// <summary>
	/// Purchase tickets for a buyer. Returns details on success and conflicts.
	/// </summary>
	/// <param name="buyer"></param>
	/// <param name="ticketNumbers"></param>
	/// <returns></returns>
	public BuyResult PurchaseTickets(string buyer, IEnumerable<int> ticketNumbers)
    {
        var purchased = new List<int>();
        var conflicts = new List<int>();

        foreach (var number in ticketNumbers)
        {
            var ticket = repository.GetByNumber(number);
            if (ticket == null || !ticket.Reserve(buyer))
            {
                conflicts.Add(number);
                continue;
            }
            repository.Save(ticket);
            purchased.Add(number);
        }

        return new BuyResult
        {
            Success = conflicts.Count == 0,
            Purchased = purchased,
            Conflicts = conflicts,
            Message = conflicts.Count == 0 ? "OK" : "Some tickets unavailable"
        };
    }

	/// <summary>
	/// Will draw a number of winners from the pool of tickets.
	/// </summary>
	/// <param name="count"></param>
	/// <param name="drawFromReserved"></param>
	/// <returns></returns>
	public IEnumerable<object> DrawWinners(int count, bool drawFromReserved)
    {
        var candidates = repository.GetAll()
                              .Where(l => !l.IsDrawn && (!drawFromReserved || l.Owner != null))
                              .ToList();

        var winners = new List<object>();

        for (var i = 0; i < count && candidates.Count > 0; i++)
        {
            var idx = this.rng.Next(candidates.Count);
            var ticket = candidates[idx];
            candidates.RemoveAt(idx);

            if (ticket.Draw())
            {
                repository.Save(ticket);
                winners.Add(new
                {
                    ticket = ticket.Number,
                    owner = ticket.Owner ?? "No owner",
                    timestamp = DateTime.UtcNow
                });
            }
        }

        return winners;
    }
}
