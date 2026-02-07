using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartClientAI.Models;
using SmartClientAI.Services;

namespace SmartClientAI.Pages.Clients;

[Authorize]
public class CreateModel : PageModel
{
    private readonly IClientService _clientService;
    private readonly ILogger<CreateModel> _logger;

    [BindProperty]
    public ClientCreateDto Client { get; set; } = new();

    public CreateModel(IClientService clientService, ILogger<CreateModel> logger)
    {
        _clientService = clientService;
        _logger = logger;
    }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            await _clientService.CreateClientAsync(Client);
            TempData["SuccessMessage"] = "Client created successfully with AI analysis!";
            return RedirectToPage("/Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating client");
            ModelState.AddModelError(string.Empty, "An error occurred while creating the client. Please try again.");
            return Page();
        }
    }
}
