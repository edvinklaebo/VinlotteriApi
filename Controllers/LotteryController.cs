using Microsoft.AspNetCore.Mvc;

using VinlotteriApi.Models;
using VinlotteriApi.Services;

namespace VinlotteriApi.Controllers;

/// <summary>
/// Controller for lottery ticket management operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class LotteryController : ControllerBase
{
    private readonly ILotteryService lotteryService;

    /// <summary>
    /// Initializes a new instance of the LotteryController
    /// </summary>
    /// <param name="lotteryService">The lottery service</param>
    public LotteryController(ILotteryService lotteryService)
    {
        this.lotteryService = lotteryService;
    }

    /// <summary>
    /// Get lottery status and ticket information
    /// </summary>
    /// <returns>Current lottery status including total tickets, sold tickets, and free tickets</returns>
    [HttpGet("tickets")]
    public IActionResult GetTickets()
    {
        var status = this.lotteryService.GetStatus();
        return Ok(status);
    }

    /// <summary>
    /// Purchase lottery tickets
    /// </summary>
    /// <param name="request">The ticket purchase request</param>
    /// <returns>Information about successful purchases and any conflicts</returns>
    [HttpPost("buy")]
    public IActionResult BuyTickets([FromBody] BuyRequest request)
    {
        if (request.TicketNumbers is null || !request.TicketNumbers.Any())
            return BadRequest("TicketNumbers required.");

        var result = this.lotteryService.PurchaseTickets(request.BuyerName ?? "Anon", request.TicketNumbers);
        
        return result.Success ? Ok(result) : Conflict(result);
    }

    /// <summary>
    /// Draw lottery winners
    /// </summary>
    /// <param name="request">The draw request with count and skip options</param>
    /// <returns>List of drawn winners</returns>
    [HttpPost("draw")]
    public IActionResult DrawWinners([FromBody] DrawRequest request)
    {
        var winners = this.lotteryService.DrawWinners(request.Count, request.DrawFromReserved);
        return Ok(winners);
    }
}
