using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartClientAI.Models;
using SmartClientAI.Services;

namespace SmartClientAI.Pages.Clients;

[Authorize]
public class EditModel : PageModel
{
    private readonly IClientService _clientService;
    private readonly ILogger<EditModel> _logger;

    [BindProperty]
    public ClientUpdateDto ClientDto { get; set; } = new();

    public string ClientId { get; set; } = string.Empty;

    public EditModel(IClientService clientService, ILogger<EditModel> logger)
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

        ClientId = id;
        ClientDto = new ClientUpdateDto
        {
            Name = client.Name,
            Email = client.Email,
            Phone = client.Phone,
            Company = client.Company,
            Notes = client.Notes
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string id)
    {
        if (!ModelState.IsValid)
        {
            ClientId = id;
            return Page();
        }

        try
        {
            var result = await _clientService.UpdateClientAsync(id, ClientDto);
            
            if (result == null)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = "Client updated successfully!";
            return RedirectToPage("/Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating client: {ClientId}", id);
            ModelState.AddModelError(string.Empty, "An error occurred while updating the client. Please try again.");
            ClientId = id;
            return Page();
        }
    }
}
