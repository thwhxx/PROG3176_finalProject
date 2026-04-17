using Microsoft.EntityFrameworkCore;
using EventService.Models;

namespace EventService.Data;

public class EventDbContext : DbContext
{
    public EventDbContext(DbContextOptions<EventDbContext> options) : base(options)
    {
    }

    public DbSet<EventItem> Events => Set<EventItem>();
}