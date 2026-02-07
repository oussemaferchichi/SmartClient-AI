using MongoDB.Driver;

namespace SmartClientAI.Services;

/// <summary>
/// Interface for MongoDB database operations
/// </summary>
public interface IMongoDbService
{
    IMongoCollection<T> GetCollection<T>(string collectionName);
}
