using AspNetCore.Identity.MongoDbCore.Models;
using MongoDbGenericRepository.Attributes;

namespace SmartClientAI.Models;

/// <summary>
/// Application role model
/// </summary>
[CollectionName("Roles")]
public class ApplicationRole : MongoIdentityRole<Guid>
{
}
