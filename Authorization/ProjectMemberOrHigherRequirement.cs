using Microsoft.AspNetCore.Authorization;

namespace Handler_and_Requirement_for_TaskStatus.Authorization;

public class ProjectMemberOrHigherRequirement : IAuthorizationRequirement
{
}
