using System.ComponentModel.DataAnnotations;

namespace SmartClientAI.Models;

/// <summary>
/// Data transfer object for updating an existing client
/// </summary>
public class ClientUpdateDto
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Invalid phone number format")]
    public string Phone { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Company name cannot exceed 100 characters")]
    public string Company { get; set; } = string.Empty;

    [StringLength(5000, ErrorMessage = "Notes cannot exceed 5000 characters")]
    public string Notes { get; set; } = string.Empty;
}
