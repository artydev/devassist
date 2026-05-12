using System.Text.Json.Serialization;
namespace DevAssist.Models;

public class ChatRequest
{
    public string? Model { get; set; }
    public List<ChatMessage> Messages { get; set; } = new();
}

public class ChatMessage
{
    [JsonPropertyName("role")] public string Role { get; set; } = "user";
    [JsonPropertyName("content")] public string Content { get; set; } = string.Empty;
}

public class ChatResponse { public string Content { get; set; } = string.Empty; }

public class AlbertChatCompletionResponse
{
    [JsonPropertyName("choices")] public List<AlbertChoice> Choices { get; set; } = new();
}

public class AlbertChoice
{
    [JsonPropertyName("message")] public ChatMessage Message { get; set; } = new();
}