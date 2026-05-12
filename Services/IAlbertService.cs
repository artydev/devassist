using DevAssist.Models;

namespace DevAssist.Services;

public interface IAlbertService
{
    /// <summary>
    /// Communicates with the Albert LLM API.
    /// </summary>
    /// <param name="request">The chat request containing history and model info.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The assistant's text response.</returns>
    Task<string> ChatAsync(ChatRequest request, CancellationToken ct);
}