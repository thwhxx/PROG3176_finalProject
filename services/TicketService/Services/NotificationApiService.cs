using System.Net.Http.Json;

namespace TicketService.Services;

public class NotificationApiService
{
    private readonly HttpClient _httpClient;

    public NotificationApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task SendNotificationAsync(string message)
    {
        await _httpClient.PostAsJsonAsync("/api/notifications", new
        {
            message
        });
    }
}