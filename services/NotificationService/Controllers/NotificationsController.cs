using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotificationService.Data;
using NotificationService.Models;

namespace NotificationService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly NotificationDbContext _context;

    public NotificationsController(NotificationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<NotificationItem>>> GetAll()
    {
        return await _context.Notifications.ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<NotificationItem>> Create(CreateNotificationRequest request)
    {
        var item = new NotificationItem
        {
            Message = request.Message,
            CreatedAt = DateTime.UtcNow
        };

        _context.Notifications.Add(item);
        await _context.SaveChangesAsync();

        return Ok(item);
    }
}