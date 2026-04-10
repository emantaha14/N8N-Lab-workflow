using System.Text.Json.Serialization;

namespace GEN_AI_LAB5.Models
{
    public class QuestionRequest
    {
        [JsonPropertyName("question")]
        public string Question { get; set; } = string.Empty;

        [JsonPropertyName("userPrompt")]
        public string UserPrompt { get; set; } = string.Empty;
    }
}