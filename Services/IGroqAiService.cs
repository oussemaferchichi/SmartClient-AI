using SmartClientAI.Models;

namespace SmartClientAI.Services;

/// <summary>
/// Interface for Groq AI analysis operations
/// </summary>
public interface IGroqAiService
{
    Task<AiAnalysis> AnalyzeClientAsync(string notes);
}
