using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartClientAI.Models;
using SmartClientAI.Services;

namespace SmartClientAI.Pages.Clients;

[Authorize]
public class DetailsModel : PageModel
{
    private readonly IClientService _clientService;
    private readonly ILogger<DetailsModel> _logger;

    public Client Client { get; set; } = new();

    public DetailsModel(IClientService clientService, ILogger<DetailsModel> logger)
    {
        _clientService = clientService;
        _logger = logger;
    }

    public async Task<IActionResult> OnGetAsync(string id)
    {
        if (string.IsNullOrEmpty(id))
        {
            return NotFound();
        }

        var client = await _clientService.GetClientByIdAsync(id);
        
        if (client == null)
        {
            return NotFound();
        }

        Client = client;
        return Page();
    }
}
