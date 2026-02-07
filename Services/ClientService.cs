using MongoDB.Driver;
using SmartClientAI.Models;

namespace SmartClientAI.Services;

/// <summary>
/// Service for managing client business logic and data operations
/// </summary>
public class ClientService : IClientService
{
    private readonly IMongoCollection<Client> _clients;
    private readonly IGroqAiService _groqAiService;
    private readonly ILogger<ClientService> _logger;

    public ClientService(
        IMongoDbService mongoDbService,
        IGroqAiService groqAiService,
        IConfiguration configuration,
        ILogger<ClientService> logger)
    {
        _groqAiService = groqAiService;
        _logger = logger;

        var collectionName = configuration.GetValue<string>("MongoDB:CollectionName") ?? "SmartClient_AI";
        _clients = mongoDbService.GetCollection<Client>(collectionName);
    }

    /// <summary>
    /// Gets all clients from the database
    /// </summary>
    public async Task<List<Client>> GetAllClientsAsync()
    {
        try
        {
            return await _clients.Find(_ => true).ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all clients");
            throw;
        }
    }

    /// <summary>
    /// Gets a client by ID
    /// </summary>
    public async Task<Client?> GetClientByIdAsync(string id)
    {
        try
        {
            var filter = Builders<Client>.Filter.Eq(c => c.Id, id);
            return await _clients.Find(filter).FirstOrDefaultAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving client with ID: {ClientId}", id);
            throw;
        }
    }

    /// <summary>
    /// Creates a new client with AI analysis
    /// </summary>
    public async Task<Client> CreateClientAsync(ClientCreateDto clientDto)
    {
        try
        {
            // Perform AI analysis
            var aiAnalysis = await _groqAiService.AnalyzeClientAsync(clientDto.Notes);

            // Create new client
            var client = new Client
            {
                Name = clientDto.Name,
                Email = clientDto.Email,
                Phone = clientDto.Phone,
                Company = clientDto.Company,
                Notes = clientDto.Notes,
                AiAnalysis = aiAnalysis,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _clients.InsertOneAsync(client);

            _logger.LogInformation("Created new client: {ClientName} with priority: {Priority}", 
                client.Name, aiAnalysis.Priority);

            return client;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating client: {ClientName}", clientDto.Name);
            throw;
        }
    }

    /// <summary>
    /// Updates an existing client and re-runs AI analysis
    /// </summary>
    public async Task<Client?> UpdateClientAsync(string id, ClientUpdateDto clientDto)
    {
        try
        {
            var existingClient = await GetClientByIdAsync(id);
            if (existingClient == null)
            {
                _logger.LogWarning("Client not found for update: {ClientId}", id);
                return null;
            }

            // Re-run AI analysis if notes changed
            AiAnalysis? aiAnalysis = existingClient.AiAnalysis;
            if (existingClient.Notes != clientDto.Notes)
            {
                aiAnalysis = await _groqAiService.AnalyzeClientAsync(clientDto.Notes);
                _logger.LogInformation("Re-analyzed client: {ClientName}, new priority: {Priority}", 
                    clientDto.Name, aiAnalysis.Priority);
            }

            // Update client
            var filter = Builders<Client>.Filter.Eq(c => c.Id, id);
            var update = Builders<Client>.Update
                .Set(c => c.Name, clientDto.Name)
                .Set(c => c.Email, clientDto.Email)
                .Set(c => c.Phone, clientDto.Phone)
                .Set(c => c.Company, clientDto.Company)
                .Set(c => c.Notes, clientDto.Notes)
                .Set(c => c.AiAnalysis, aiAnalysis)
                .Set(c => c.UpdatedAt, DateTime.UtcNow);

            await _clients.UpdateOneAsync(filter, update);

            return await GetClientByIdAsync(id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating client: {ClientId}", id);
            throw;
        }
    }

    /// <summary>
    /// Deletes a client by ID
    /// </summary>
    public async Task<bool> DeleteClientAsync(string id)
    {
        try
        {
            var filter = Builders<Client>.Filter.Eq(c => c.Id, id);
            var result = await _clients.DeleteOneAsync(filter);

            if (result.DeletedCount > 0)
            {
                _logger.LogInformation("Deleted client: {ClientId}", id);
                return true;
            }

            _logger.LogWarning("Client not found for deletion: {ClientId}", id);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting client: {ClientId}", id);
            throw;
        }
    }

    /// <summary>
    /// Searches clients by query string and/or priority filter
    /// </summary>
    public async Task<List<Client>> SearchClientsAsync(string? query = null, string? priority = null)
    {
        try
        {
            var filterBuilder = Builders<Client>.Filter;
            var filters = new List<FilterDefinition<Client>>();

            // Text search across name, company, and keywords
            if (!string.IsNullOrWhiteSpace(query))
            {
                var searchFilter = filterBuilder.Or(
                    filterBuilder.Regex(c => c.Name, new MongoDB.Bson.BsonRegularExpression(query, "i")),
                    filterBuilder.Regex(c => c.Company, new MongoDB.Bson.BsonRegularExpression(query, "i")),
                    filterBuilder.AnyEq(c => c.AiAnalysis!.Keywords, query)
                );
                filters.Add(searchFilter);
            }

            // Priority filter
            if (!string.IsNullOrWhiteSpace(priority))
            {
                filters.Add(filterBuilder.Eq(c => c.AiAnalysis!.Priority, priority));
            }

            // Combine filters
            var finalFilter = filters.Count > 0
                ? filterBuilder.And(filters)
                : filterBuilder.Empty;

            return await _clients.Find(finalFilter).ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching clients with query: {Query}, priority: {Priority}", query, priority);
            throw;
        }
    }

    /// <summary>
    /// Gets dashboard statistics
    /// </summary>
    public async Task<DashboardStats> GetDashboardStatsAsync()
    {
        try
        {
            var allClients = await GetAllClientsAsync();

            var stats = new DashboardStats
            {
                TotalClients = allClients.Count,
                HighPriorityClients = allClients.Count(c => c.AiAnalysis?.Priority == "High"),
                MediumPriorityClients = allClients.Count(c => c.AiAnalysis?.Priority == "Medium"),
                LowPriorityClients = allClients.Count(c => c.AiAnalysis?.Priority == "Low"),
                RecentClients = allClients.OrderByDescending(c => c.CreatedAt).Take(10).ToList()
            };

            return stats;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting dashboard statistics");
            throw;
        }
    }
}
