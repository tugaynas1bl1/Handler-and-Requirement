namespace Handler_and_Requirement_for_TaskStatus.Models;
using Microsoft.AspNetCore.Identity;

public class ApplicationUser: IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; } = null;
    public ICollection<ProjectMember> ProjectMemberships { get; set; }
                = new List<ProjectMember>();
}
