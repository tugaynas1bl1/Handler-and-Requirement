using Handler_and_Requirement_for_TaskStatus.Data;
using Handler_and_Requirement_for_TaskStatus.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Handler_and_Requirement_for_TaskStatus.Authorization;

public class ProjectMemberOrHigherHandler
    : AuthorizationHandler<ProjectMemberOrHigherRequirement, Project>
{
    private readonly TaskFlowDbContext _context;

    public ProjectMemberOrHigherHandler(TaskFlowDbContext context)
    {
        _context = context;
    }

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, ProjectMemberOrHigherRequirement requirement, Project resource)
    {
        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return;

        if (context.User.IsInRole("Admin"))
        {
            context.Succeed(requirement);
            return;
        }

        if (context.User.IsInRole("Manager") && resource.OwnerId == userId)
        {
            context.Succeed(requirement);
            return;
        }

        var isMember = await _context
                            .ProjectMembers
                            .AnyAsync(m => m.ProjectId == resource.Id && m.UserId == userId);
        if (isMember)
            context.Succeed(requirement);
    }
}
