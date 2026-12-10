using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using HealthGear.Application.Common.Interfaces;
using Microsoft.Extensions.Options;

namespace HealthGear.Infrastructure.LanguageModels;

/// <summary>
/// Клієнт методу <c>generateContent</c> Google Gemini API.
/// </summary>
public class GeminiClient(HttpClient httpClient, IOptions<GeminiOptions> options) : ILanguageModelClient
{
    private const string ApiKeyHeader = "x-goog-api-key";

    // Низька температура робить підсумок стриманим і ближчим до фактів журналу.
    private const double Temperature = 0.2;

    private readonly GeminiOptions _options = options.Value;

    public string ModelName => _options.Model;

    public bool IsConfigured => !string.IsNullOrWhiteSpace(_options.ApiKey);

    public async Task<string> GenerateAsync(string prompt, CancellationToken cancellationToken)
    {
        if (!IsConfigured)
        {
            throw new LanguageModelUnavailableException("Gemini API key is not configured.");
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, $"models/{_options.Model}:generateContent")
        {
            Content = JsonContent.Create(new GenerateContentRequest(
                [new Content([new Part(prompt)])],
                new GenerationConfig(Temperature)))
        };
        request.Headers.Add(ApiKeyHeader, _options.ApiKey);

        try
        {
            using var response = await httpClient.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                throw new LanguageModelUnavailableException($"Gemini API returned status {(int)response.StatusCode}.");
            }

            var body = await response.Content.ReadFromJsonAsync<GenerateContentResponse>(cancellationToken);
            var text = body?.Candidates?.FirstOrDefault()?.Content?.Parts?
                .Select(p => p.Text)
                .FirstOrDefault(t => !string.IsNullOrWhiteSpace(t));

            return text ?? throw new LanguageModelUnavailableException("Gemini API returned an empty answer.");
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            // Тайм-аут або мережевий збій не мають зривати запит: викликач перейде до резервного алгоритму.
            throw new LanguageModelUnavailableException("Gemini API is unavailable.", exception);
        }
    }

    private sealed record GenerateContentRequest(
        [property: JsonPropertyName("contents")] IReadOnlyList<Content> Contents,
        [property: JsonPropertyName("generationConfig")] GenerationConfig GenerationConfig);

    private sealed record GenerationConfig([property: JsonPropertyName("temperature")] double Temperature);

    private sealed record Content([property: JsonPropertyName("parts")] IReadOnlyList<Part>? Parts);

    private sealed record Part([property: JsonPropertyName("text")] string? Text);

    private sealed record Candidate([property: JsonPropertyName("content")] Content? Content);

    private sealed record GenerateContentResponse(
        [property: JsonPropertyName("candidates")] IReadOnlyList<Candidate>? Candidates);
}
