using GEN_AI_LAB5.Models;

namespace GEN_AI_LAB5.Services
{
    public interface IAIService
    {
        Task<AIResponse> AskAsync(QuestionRequest request, CancellationToken cancellationToken = default);
    }
}