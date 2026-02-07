using Microsoft.AspNetCore.Mvc;
using SmartClientAI.Models;
using SmartClientAI.Services;

namespace SmartClientAI.Controllers;

/// <summary>
/// API controller for dashboard statistics
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IClientService _clientService;
    private readonly ILogger<DashboardController> _logger;

    public DashboardController(IClientService clientService, ILogger<DashboardController> logger)
    {
        _clientService = clientService;
        _logger = logger;
    }

    /// <summary>
    /// GET /api/dashboard - Get dashboard statistics
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<DashboardStats>> GetDashboardStats()
    {
        try
        {
            var stats = await _clientService.GetDashboardStatsAsync();
            return Ok(stats);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving dashboard statistics");
            return StatusCode(500, "Internal server error");
        }
    }
}
