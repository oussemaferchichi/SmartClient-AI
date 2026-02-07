using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SmartClientAI.Models;

/// <summary>
/// Represents a client in the CRM system
/// </summary>
public class Client
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("email")]
    public string Email { get; set; } = string.Empty;

    [BsonElement("phone")]
    public string Phone { get; set; } = string.Empty;

    [BsonElement("company")]
    public string Company { get; set; } = string.Empty;

    [BsonElement("notes")]
    public string Notes { get; set; } = string.Empty;

    [BsonElement("userId")]
    public string UserId { get; set; } = string.Empty;

    [BsonElement("aiAnalysis")]
    public AiAnalysis? AiAnalysis { get; set; }

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("updatedAt")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// AI-generated analysis results for a client
/// </summary>
public class AiAnalysis
{
    [BsonElement("priority")]
    public string Priority { get; set; } = "Medium";

    [BsonElement("summary")]
    public string Summary { get; set; } = string.Empty;

    [BsonElement("keywords")]
    public List<string> Keywords { get; set; } = new();
}
