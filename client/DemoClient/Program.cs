using System.Net.Http.Json;

var eventClient = new HttpClient { BaseAddress = new Uri("http://localhost:5001") };
var ticketClient = new HttpClient { BaseAddress = new Uri("http://localhost:5002") };
var notificationClient = new HttpClient { BaseAddress = new Uri("http://localhost:5003") };

Console.WriteLine("Creating event...");
var eventResponse = await eventClient.PostAsJsonAsync("/api/events", new
{
    name = "Microservices Workshop",
    location = "Waterloo",
    date = DateTime.UtcNow.AddDays(7)
});

var createdEvent = await eventResponse.Content.ReadFromJsonAsync<EventResponse>();
Console.WriteLine($"Event created with ID: {createdEvent?.Id}");

Console.WriteLine("Creating ticket...");
var ticketResponse = await ticketClient.PostAsJsonAsync("/api/tickets", new
{
    eventId = createdEvent?.Id ?? 1,
    customerName = "Thu Huynh",
    quantity = 1
});

var ticketContent = await ticketResponse.Content.ReadAsStringAsync();
Console.WriteLine($"Ticket response: {ticketContent}");

Console.WriteLine("Fetching notifications...");
var notifications = await notificationClient.GetStringAsync("/api/notifications");
Console.WriteLine(notifications);

public class EventResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public DateTime Date { get; set; }
}