using AYMAN.Brain.Core.Interfaces;
using AYMAN.Brain.Core.Models;
using Google.GenAI;
using Google.GenAI.Types;
using Microsoft.Extensions.Configuration;

namespace AYMAN.Brain.Providers.Gemini;

public class GeminiProvider : IAiProvider
{
    private readonly Client _client;

    public string ProviderName => "Gemini";

    public string ModelName => "gemini-3.5-flash-lite";

    public GeminiProvider(IConfiguration configuration)
    {
        var apiKey = configuration["Gemini:ApiKey"];

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException(
                "Gemini API Key lama helin.");
        }

        _client = new Client(apiKey: apiKey);
    }

    public async Task<string> GenerateResponseAsync(
        AiRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var messages = new List<string>();

        foreach (var message in request.Messages)
        {
            var role = message.Role.Equals(
                "assistant",
                StringComparison.OrdinalIgnoreCase)
                ? "MODEL"
                : message.Role.ToUpperInvariant();

            messages.Add($"{role}:\n{message.Content}");
        }

        if (!string.IsNullOrWhiteSpace(request.Prompt))
        {
            messages.Add("USER:\n" + request.Prompt);
        }

        var contents = string.Join("\n\n", messages);

        var config = new GenerateContentConfig
        {
            SystemInstruction = string.IsNullOrWhiteSpace(request.SystemPrompt)
                ? null
                : new Content
                {
                    Parts =
                    [
                        new Part { Text = request.SystemPrompt }
                    ]
                },
            Temperature = request.Temperature,
            MaxOutputTokens = request.MaxTokens
        };

        var response = await _client.Models.GenerateContentAsync(
            model: request.Model ?? ModelName,
            contents: contents,
            config: config,
            cancellationToken: cancellationToken);

        var answer = response.Text;

        if (string.IsNullOrWhiteSpace(answer))
        {
            throw new InvalidOperationException(
                "Gemini jawaab madhan ayuu soo celiyey.");
        }

        return answer;
    }
}
