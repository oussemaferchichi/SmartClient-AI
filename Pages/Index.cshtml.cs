using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartClientAI.Models;
using SmartClientAI.Services;

namespace SmartClientAI.Pages;

[Authorize]
public class IndexModel : PageModel
{
    private readonly IClientService _clientService;
    private readonly ILogger<IndexModel> _logger;

    public DashboardStats DashboardStats { get; set; } = new();
    public List<Client> Clients { get; set; } = new();
    public string? SearchQuery { get; set; }
    public string? PriorityFilter { get; set; }

    public IndexModel(IClientService clientService, ILogger<IndexModel> logger)
    {
        _clientService = clientService;
        _logger = logger;
    }

    public async Task OnGetAsync(string? search, string? priority)
    {
        try
        {
            SearchQuery = search;
            PriorityFilter = priority;

            // Get dashboard statistics
            DashboardStats = await _clientService.GetDashboardStatsAsync();

            // Get clients (with optional filtering)
            if (!string.IsNullOrEmpty(search) || !string.IsNullOrEmpty(priority))
            {
                Clients = await _clientService.SearchClientsAsync(search, priority);
            }
            else
            {
                Clients = await _clientService.GetAllClientsAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading dashboard");
            Clients = new List<Client>();
        }
    }

    public async Task<IActionResult> OnPostDeleteAsync(string id)
    {
        if (string.IsNullOrEmpty(id))
        {
            return RedirectToPage();
        }

        try
        {
            var result = await _clientService.DeleteClientAsync(id);
            
            if (result)
            {
                TempData["SuccessMessage"] = "Client deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Client not found.";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting client: {ClientId}", id);
            TempData["ErrorMessage"] = "An error occurred while deleting the client.";
        }

        return RedirectToPage();
    }
}
