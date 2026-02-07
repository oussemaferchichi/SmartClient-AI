using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartClientAI.Services;

namespace SmartClientAI.Pages.Clients;

public class DeleteModel : PageModel
{
    private readonly IClientService _clientService;
    private readonly ILogger<DeleteModel> _logger;

    public DeleteModel(IClientService clientService, ILogger<DeleteModel> logger)
    {
        _clientService = clientService;
        _logger = logger;
    }

    public async Task<IActionResult> OnPostAsync(string id)
    {
        if (string.IsNullOrEmpty(id))
        {
            return NotFound();
        }

        try
        {
            var result = await _clientService.DeleteClientAsync(id);
            
            if (!result)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = "Client deleted successfully!";
            return RedirectToPage("/Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting client: {ClientId}", id);
            TempData["ErrorMessage"] = "An error occurred while deleting the client.";
            return RedirectToPage("/Index");
        }
    }
}
