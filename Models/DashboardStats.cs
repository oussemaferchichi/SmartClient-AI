namespace SmartClientAI.Models;

/// <summary>
/// Dashboard statistics and metrics
/// </summary>
public class DashboardStats
{
    public int TotalClients { get; set; }
    public int HighPriorityClients { get; set; }
    public int MediumPriorityClients { get; set; }
    public int LowPriorityClients { get; set; }
    public List<Client> RecentClients { get; set; } = new();
}
