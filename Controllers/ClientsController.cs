using Microsoft.AspNetCore.Mvc;
using SmartClientAI.Models;
using SmartClientAI.Services;

namespace SmartClientAI.Controllers;

/// <summary>
/// API controller for client operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ClientsController : ControllerBase
{
    private readonly IClientService _clientService;
    private readonly ILogger<ClientsController> _logger;

    public ClientsController(IClientService clientService, ILogger<ClientsController> logger)
    {
        _clientService = clientService;
        _logger = logger;
    }

    /// <summary>
    /// GET /api/clients - Get all clients
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<Client>>> GetAllClients()
    {
        try
        {
            var clients = await _clientService.GetAllClientsAsync();
            return Ok(clients);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving clients");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// GET /api/clients/{id} - Get client by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Client>> GetClientById(string id)
    {
        try
        {
            var client = await _clientService.GetClientByIdAsync(id);
            
            if (client == null)
            {
                return NotFound($"Client with ID {id} not found");
            }

            return Ok(client);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving client: {ClientId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// POST /api/clients - Create a new client
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Client>> CreateClient([FromBody] ClientCreateDto clientDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var client = await _clientService.CreateClientAsync(clientDto);
            return CreatedAtAction(nameof(GetClientById), new { id = client.Id }, client);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating client");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// PUT /api/clients/{id} - Update an existing client
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<Client>> UpdateClient(string id, [FromBody] ClientUpdateDto clientDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var client = await _clientService.UpdateClientAsync(id, clientDto);
            
            if (client == null)
            {
                return NotFound($"Client with ID {id} not found");
            }

            return Ok(client);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating client: {ClientId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// DELETE /api/clients/{id} - Delete a client
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteClient(string id)
    {
        try
        {
            var result = await _clientService.DeleteClientAsync(id);
            
            if (!result)
            {
                return NotFound($"Client with ID {id} not found");
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting client: {ClientId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// GET /api/clients/search - Search clients by query and/or priority
    /// </summary>
    [HttpGet("search")]
    public async Task<ActionResult<List<Client>>> SearchClients([FromQuery] string? query, [FromQuery] string? priority)
    {
        try
        {
            var clients = await _clientService.SearchClientsAsync(query, priority);
            return Ok(clients);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching clients");
            return StatusCode(500, "Internal server error");
        }
    }
}
