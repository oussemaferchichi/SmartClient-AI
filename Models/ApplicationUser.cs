using AspNetCore.Identity.MongoDbCore.Models;
using MongoDbGenericRepository.Attributes;

namespace SmartClientAI.Models;

/// <summary>
/// Application user model extending MongoDbIdentity
/// </summary>
[CollectionName("Users")]
public class ApplicationUser : MongoIdentityUser<Guid>
{
    public string? FullName { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
