using DevAssist.Models;


namespace DevAssist.Services;

public class AlbertService : IAlbertService
{
    private readonly HttpClient _http;
    public AlbertService(HttpClient http) => _http = http;

    public async Task<string> ChatAsync(ChatRequest request, CancellationToken ct)
    {
        var payload = new
        {
            model = "openai/gpt-oss-120b",
            messages = request.Messages,
            temperature = 0.7
        };

        var response = await _http.PostAsJsonAsync("v1/chat/completions", payload, ct);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<AlbertChatCompletionResponse>(ct);
        return result?.Choices?.FirstOrDefault()?.Message?.Content ?? "No response";
    }
}