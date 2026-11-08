using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using RecallFrame.Core.Interfaces;

namespace RecallFrame.Services.AI;
using RecallFrame.Services.AI;

/// <summary>
/// Sends an image to Gemini only when DescribeAsync is explicitly called.
/// Consent is enforced by AiDescriptionForm before this call.
/// Uses GEMINI_API_KEY from the process environment; never stores it in the repository.
/// </summary>
public sealed class GeminiImageDescriptionService : IImageDescriptionService
{
    
    private static readonly HttpClient Client = new()
    {
        Timeout = TimeSpan.FromSeconds(55)
    };

    private const long MaxImageSizeBytes = 15L * 1024 * 1024;
    private readonly string _apiKey;
    private readonly string _model;

    public GeminiImageDescriptionService(string apiKey, string model = "gemini-2.5-flash")
    {
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new ArgumentException("Gemini API key is missing.", nameof(apiKey));

        if (string.IsNullOrWhiteSpace(model) ||
            !System.Text.RegularExpressions.Regex.IsMatch(model, @"^[a-zA-Z0-9._-]+$"))
            throw new ArgumentException("Invalid Gemini model name.", nameof(model));

        _apiKey = apiKey;
        _model = model;
    }

    public static GeminiImageDescriptionService? FromEnvironment()
    {
        string? key = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
        if (string.IsNullOrWhiteSpace(key)) return null;
        string model = Environment.GetEnvironmentVariable("GEMINI_MODEL") ?? "gemini-2.5-flash";
        return new GeminiImageDescriptionService(key, model);
    }

    public async Task<string> DescribeAsync(string imagePath, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath))
            throw new FileNotFoundException("Screenshot image was not found.", imagePath);

        string extension = Path.GetExtension(imagePath).ToLowerInvariant();
        string mimeType = extension switch
        {
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".webp" => "image/webp",
            ".gif" => "image/gif",
            _ => throw new NotSupportedException("Use PNG, JPEG, WEBP or GIF for Gemini image descriptions.")
        };

        var fileInfo = new FileInfo(imagePath);
        if (fileInfo.Length <= 0 || fileInfo.Length > MaxImageSizeBytes)
            throw new InvalidOperationException("Image must be nonempty and at most 15 MB.");

        byte[] imageBytes = await File.ReadAllBytesAsync(imagePath, cancellationToken);
        var payload = new
        {
            contents = new[]
            {
                new
                {
                    role = "user",
                    parts = new object[]
                    {
                        new { text = "Write a concise, factual, searchable description of this screenshot. Mention visible objects, layout, key text where legible, and useful visual details. Do not invent unseen content. Respond in the same language as the prominent text in the screenshot if possible." },
                        new { inline_data = new { mime_type = mimeType, data = Convert.ToBase64String(imageBytes) } }
                    }
                }
            }
        };

        string url = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent";
        using var request = new HttpRequestMessage(HttpMethod.Post, url);
        request.Headers.Add("x-goog-api-key", _apiKey);
        request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
        using HttpResponseMessage response = await Client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        string responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            string message = response.StatusCode switch
            {
                HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden => "Gemini rejected the API key or access is not permitted.",
                HttpStatusCode.TooManyRequests => "Gemini rate limit exceeded. Please try again later.",
                HttpStatusCode.NotFound => "The configured Gemini model was not found. Check GEMINI_MODEL.",
                _ => $"Gemini request failed (HTTP {(int)response.StatusCode})."
            };
            throw new HttpRequestException(message);
        }

        using JsonDocument json = JsonDocument.Parse(responseBody);
        if (!json.RootElement.TryGetProperty("candidates", out JsonElement candidates) ||
            candidates.ValueKind != JsonValueKind.Array || candidates.GetArrayLength() == 0 ||
            !candidates[0].TryGetProperty("content", out JsonElement content) ||
            !content.TryGetProperty("parts", out JsonElement parts) ||
            parts.ValueKind != JsonValueKind.Array)
            throw new InvalidOperationException("Gemini returned no usable description.");

        var text = new StringBuilder();
        foreach (JsonElement part in parts.EnumerateArray())
        {
            if (part.TryGetProperty("text", out JsonElement value) && value.ValueKind == JsonValueKind.String)
            {
                if (text.Length > 0) text.AppendLine();
                text.Append(value.GetString());
            }
        }
        string result = text.ToString().Trim();
        if (string.IsNullOrWhiteSpace(result))
            throw new InvalidOperationException("Gemini returned an empty description.");
        return result;
    }
    

}
