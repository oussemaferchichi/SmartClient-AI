using SmartClientAI.Models;

namespace SmartClientAI.Services;

/// <summary>
/// Interface for client business logic operations
/// </summary>
public interface IClientService
{
    Task<List<Client>> GetAllClientsAsync();
    Task<Client?> GetClientByIdAsync(string id);
    Task<Client> CreateClientAsync(ClientCreateDto clientDto);
    Task<Client?> UpdateClientAsync(string id, ClientUpdateDto clientDto);
    Task<bool> DeleteClientAsync(string id);
    Task<List<Client>> SearchClientsAsync(string? query = null, string? priority = null);
    Task<DashboardStats> GetDashboardStatsAsync();
}
