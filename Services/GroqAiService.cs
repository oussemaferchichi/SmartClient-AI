using System.Text;
using System.Text.Json;
using SmartClientAI.Models;

namespace SmartClientAI.Services;

/// <summary>
/// Service for analyzing client data using Groq AI
/// </summary>
public class GroqAiService : IGroqAiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<GroqAiService> _logger;
    private readonly string _apiKey;
    private readonly string _model;

    public GroqAiService(IConfiguration configuration, IHttpClientFactory httpClientFactory, ILogger<GroqAiService> logger)
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient();
        
        _apiKey = configuration.GetValue<string>("GroqAI:ApiKey") ?? throw new ArgumentNullException("GroqAI:ApiKey");
        _model = configuration.GetValue<string>("GroqAI:Model") ?? "llama-3.1-70b-versatile";

        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
    }

    /// <summary>
    /// Analyzes client notes/CV text using Groq AI and returns structured analysis
    /// </summary>
    public async Task<AiAnalysis> AnalyzeClientAsync(string notes)
    {
        if (string.IsNullOrWhiteSpace(notes))
        {
            _logger.LogWarning("Empty notes provided for AI analysis");
            return new AiAnalysis
            {
                Priority = "Low",
                Summary = "No information provided",
                Keywords = new List<string>()
            };
        }

        try
        {
            var prompt = BuildAnalysisPrompt(notes);
            var response = await CallGroqApiAsync(prompt);
            return ParseAiResponse(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during AI analysis");
            return new AiAnalysis
            {
                Priority = "Medium",
                Summary = "AI analysis failed. Manual review required.",
                Keywords = new List<string> { "analysis-failed" }
            };
        }
    }

    /// <summary>
    /// Builds a structured prompt for client analysis
    /// </summary>
    private string BuildAnalysisPrompt(string notes)
    {
        return $@"You are an AI assistant helping analyze client information for a CRM system.

Analyze the following client notes or CV text and provide:
1. Priority Level: Classify as ""High"", ""Medium"", or ""Low"" based on:
   - Potential business value
   - Engagement level indicated in the notes
   - Client's professional status and company
   - Urgency or importance signals

2. Professional Summary: A concise 3-5 line summary highlighting:
   - Key professional details
   - Notable achievements or capabilities
   - Business relevance

3. Keywords: Extract 5-10 important keywords that capture:
   - Skills
   - Industries
   - Technologies
   - Important terms

Client Information:
{notes}

IMPORTANT: Respond ONLY with valid JSON in this exact format:
{{
  ""priority"": ""High"",
  ""summary"": ""Professional summary here"",
  ""keywords"": [""keyword1"", ""keyword2"", ""keyword3""]
}}

Do not include any text before or after the JSON object.";
    }

    /// <summary>
    /// Calls the Groq API with the given prompt
    /// </summary>
    private async Task<string> CallGroqApiAsync(string prompt)
    {
        var requestBody = new
        {
            model = _model,
            messages = new[]
            {
                new { role = "user", content = prompt }
            },
            temperature = 0.3,
            max_tokens = 1000
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync("https://api.groq.com/openai/v1/chat/completions", content);
        
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            _logger.LogError("Groq API error: {StatusCode} - {Error}", response.StatusCode, errorContent);
            throw new HttpRequestException($"Groq API request failed: {response.StatusCode}");
        }

        var responseJson = await response.Content.ReadAsStringAsync();
        
        using var document = JsonDocument.Parse(responseJson);
        var messageContent = document.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString();

        return messageContent ?? throw new Exception("Empty response from Groq API");
    }

    /// <summary>
    /// Parses the AI response JSON into an AiAnalysis object
    /// </summary>
    private AiAnalysis ParseAiResponse(string responseContent)
    {
        try
        {
            // Clean the response - sometimes AI might add markdown code blocks
            var cleanedResponse = responseContent.Trim();
            if (cleanedResponse.StartsWith("```json"))
            {
                cleanedResponse = cleanedResponse.Substring(7);
            }
            if (cleanedResponse.StartsWith("```"))
            {
                cleanedResponse = cleanedResponse.Substring(3);
            }
            if (cleanedResponse.EndsWith("```"))
            {
                cleanedResponse = cleanedResponse.Substring(0, cleanedResponse.Length - 3);
            }
            cleanedResponse = cleanedResponse.Trim();

            var jsonDoc = JsonDocument.Parse(cleanedResponse);
            var root = jsonDoc.RootElement;

            var priority = root.GetProperty("priority").GetString() ?? "Medium";
            var summary = root.GetProperty("summary").GetString() ?? "No summary available";
            
            var keywords = new List<string>();
            if (root.TryGetProperty("keywords", out var keywordsArray))
            {
                foreach (var keyword in keywordsArray.EnumerateArray())
                {
                    var kw = keyword.GetString();
                    if (!string.IsNullOrEmpty(kw))
                    {
                        keywords.Add(kw);
                    }
                }
            }

            // Validate priority value
            if (priority != "High" && priority != "Medium" && priority != "Low")
            {
                _logger.LogWarning("Invalid priority value: {Priority}, defaulting to Medium", priority);
                priority = "Medium";
            }

            return new AiAnalysis
            {
                Priority = priority,
                Summary = summary,
                Keywords = keywords
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to parse AI response: {Response}", responseContent);
            throw new Exception("Failed to parse AI response", ex);
        }
    }
}
