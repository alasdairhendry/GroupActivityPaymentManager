using Microsoft.AspNetCore.Identity;

namespace Domain.Models.Dbos;

public class ApplicationUser : IdentityUser<Guid>
{
    // Navigation
    private ICollection<Group> Groups { get; set; }
}