using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketService.Data;
using TicketService.Models;
using TicketService.Services;

namespace TicketService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly TicketDbContext _context;
    private readonly EventApiService _eventApiService;
    private readonly NotificationApiService _notificationApiService;

    public TicketsController(
        TicketDbContext context,
        EventApiService eventApiService,
        NotificationApiService notificationApiService)
    {
        _context = context;
        _eventApiService = eventApiService;
        _notificationApiService = notificationApiService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TicketItem>>> GetAll()
    {
        return await _context.Tickets.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TicketItem>> GetById(int id)
    {
        var item = await _context.Tickets.FindAsync(id);

        if (item == null)
            return NotFound();

        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<TicketItem>> Create(CreateTicketRequest request)
    {
        var exists = await _eventApiService.EventExistsAsync(request.EventId);
        if (!exists)
        {
            return BadRequest(new { message = "Event does not exist." });
        }

        var ticket = new TicketItem
        {
            EventId = request.EventId,
            CustomerName = request.CustomerName,
            Quantity = request.Quantity
        };

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        await _notificationApiService.SendNotificationAsync(
            $"Ticket created for {ticket.CustomerName} for event {ticket.EventId}");

        return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ticket);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.Tickets.FindAsync(id);

        if (item == null)
            return NotFound();

        _context.Tickets.Remove(item);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}