namespace TicketService.Services;

public class EventApiService
{
    private readonly HttpClient _httpClient;

    public EventApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<bool> EventExistsAsync(int eventId)
    {
        var response = await _httpClient.GetAsync($"/api/events/{eventId}");
        return response.IsSuccessStatusCode;
    }
}