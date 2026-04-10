using System.Net.Http.Json;
using System.Text.Json;
using GEN_AI_LAB5.Models;

namespace GEN_AI_LAB5.Services
{
    public class AIService : IAIService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public AIService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<AIResponse> AskAsync(QuestionRequest request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.Question))
            {
                throw new ArgumentException("Question is required.", nameof(request));
            }

            var client = _httpClientFactory.CreateClient("N8nApi");
            var endpoint = _configuration.GetSection("N8nApi")["Endpoint"];
            if (string.IsNullOrWhiteSpace(endpoint))
            {
                throw new InvalidOperationException("N8nApi:Endpoint is missing from configuration.");
            }

            var payloadRequest = new { userPrompt = request.Question };
            using var response = await client.PostAsJsonAsync(endpoint, payloadRequest, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException("The AI service is temporarily unavailable.");
            }

            var payload = await response.Content.ReadFromJsonAsync<AIResponse>(cancellationToken: cancellationToken);
            if (payload is null || string.IsNullOrWhiteSpace(payload.Answer))
            {
                throw new InvalidOperationException("The AI service returned an invalid response.");
            }

            payload.Answer = NormalizeAnswer(payload.Answer);

            return payload;
        }

        private static string NormalizeAnswer(string answer)
        {
            var value = answer.Trim();
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            // Handles values like "\"text\"" from JSON.stringify on a plain string.
            if (value.Length > 1 && value.StartsWith('"') && value.EndsWith('"'))
            {
                try
                {
                    var unwrapped = JsonSerializer.Deserialize<string>(value);
                    if (!string.IsNullOrWhiteSpace(unwrapped))
                    {
                        return unwrapped;
                    }
                }
                catch (JsonException)
                {
                }
            }

            return value;
        }
    }
}