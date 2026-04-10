using System.Text.Json.Serialization;

namespace GEN_AI_LAB5.Models
{
    public class AIResponse
    {
        [JsonPropertyName("answer")]
        public string Answer { get; set; } = string.Empty;
    }
}