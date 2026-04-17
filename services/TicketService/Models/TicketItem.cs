namespace TicketService.Models;

public class TicketItem
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int Quantity { get; set; }
}