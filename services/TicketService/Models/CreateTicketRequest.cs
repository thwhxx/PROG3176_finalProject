namespace TicketService.Models;

public class CreateTicketRequest
{
    public int EventId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int Quantity { get; set; }
}