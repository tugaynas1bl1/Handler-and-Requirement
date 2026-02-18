using Handler_and_Requirement_for_TaskStatus.Common;
using Handler_and_Requirement_for_TaskStatus.DTOs;
using Handler_and_Requirement_for_TaskStatus.DTOs.Project_DTOs;
using Handler_and_Requirement_for_TaskStatus.Models;
using Handler_and_Requirement_for_TaskStatus.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Handler_and_Requirement_for_TaskStatus.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Policy = "UserOrAbove")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;
    private readonly IAuthorizationService _authorizationService;

    private string? UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier);

    private IList<string> UserRoles =>
        User.Claims.Where(c => c.Type == ClaimTypes.Role)
        .Select(c => c.Value)
        .ToList();

    public ProjectsController(IProjectService projectService, IAuthorizationService authorizationService)
    {
        _projectService = projectService;
        _authorizationService = authorizationService;
    }

    /// <summary>
    ///  Creates a new project
    /// </summary>
    /// <param name="createProjectDto">They payload used to create project</param>
    /// <returns>The created project wrapped ProjectResponseDto</returns>
    /// <response code="201">The project was successfully created</response>
    /// <response code="400">The request body is invalid</response>

    [HttpPost]
    //[Authorize(Roles = "Admin, Manager")]
    [Authorize(Policy = "AdminOrManager")]
    public async Task<ActionResult<ApiResponse<ProjectResponseDto>>> Create([FromBody] CreateProjectDto createProjectDto)
    {
        var ownerId = UserId ?? throw new InvalidOperationException("User ID not found in claims");

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var createdProject = await _projectService.CreateAsync(createProjectDto, ownerId);

        return CreatedAtAction(nameof(GetById), new { id = createdProject.Id },
            ApiResponse<ProjectResponseDto>.SuccessResponse(createdProject, "Project created successfully"));
    }

    /// <summary>
    /// Retrives a project by its identificator
    /// </summary>
    /// <param name="id">The project identifier</param>
    /// <returns>The project details</returns>
    /// <response code="201">The project was found and returned</response>
    /// <response code="400">The project with specified identificator not found</response>

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ProjectResponseDto>>> GetById(int id)
    {
        var project = await _projectService.GetProjectEntityAsync(id);

        if (project is null)
            return NotFound($"Project with ID {id} not found!");

        var authorizationResult = await _authorizationService.AuthorizeAsync(User, project, "ProjectMemberOrHigher");

        if (!authorizationResult.Succeeded)
            return Forbid();

        var dto = await _projectService.GetByIdAsync(id);

        return Ok(ApiResponse<ProjectResponseDto>.SuccessResponse(dto!));
    }


    [HttpGet]
    //[Authorize(Roles = "Admin, Manager, User")]
    [Authorize(Policy = "UserOrAbove")]
    public async Task<ActionResult<IEnumerable<ProjectResponseDto>>> GetAll()
    {
        var userId = UserId ?? throw new InvalidOperationException("User ID not found in claims");
        var projects = await _projectService.GetAllForUserAsync(userId, UserRoles);
        return Ok(projects);
    }

    [HttpPut]
    public async Task<ActionResult<ProjectResponseDto>> Update(int id, [FromBody] UpdateProjectDto updateProjectDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existingProject = await _projectService.GetProjectEntityAsync(id);

        if (existingProject is null)
            return NotFound($"Project with ID {id} not found");

        var authorizationResult = await _authorizationService.AuthorizeAsync(User, existingProject, "ProjectOwnerOrAdmin");

        if (!authorizationResult.Succeeded)
            return Forbid();

        var updatedProject = await _projectService.UpdateAsync(id, updateProjectDto);

        return Ok(updatedProject);
    }

    [HttpDelete("{id}")]
    //[Authorize(Roles = "Admin")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<bool>> Delete(int id)
    {
        var existingProject = await _projectService.GetProjectEntityAsync(id);

        if (existingProject is null)
            return NotFound($"Project with ID {id} not found");

        var authorizationResult = await _authorizationService.AuthorizeAsync(User, existingProject, "ProjectOwnerOrAdmin");

        if (!authorizationResult.Succeeded)
            return Forbid();

        var isDeleted = await _projectService.DeleteAsync(id);

        if (!isDeleted)
            return NotFound($"Project with ID {id} not found");

        return NoContent();
    }

    [HttpGet("{projectId}/members")]
    public async Task<ActionResult<ApiResponse<IEnumerable<ProjectMemberResponseDto>>>> GetMembers(int projectId)
    {
        var project = await _projectService.GetProjectEntityAsync(projectId);

        if (project is null)
            return NotFound($"Project with ID {projectId} not found");

        var authorizationResult = await _authorizationService.AuthorizeAsync(User, project, "ProjectOwnerOrAdmin");

        if (!authorizationResult.Succeeded)
            return Forbid();

        var members = await _projectService.GetMembersAsync(projectId);

        return Ok(ApiResponse<IEnumerable<ProjectMemberResponseDto>>.SuccessResponse(members));
    }

    [HttpGet("{projectId}/available-users")]
    public async Task<ActionResult<ApiResponse<IEnumerable<AvailableUserDto>>>> GetAvailableUsersToAdd(int projectId)
    {
        var project = await _projectService.GetProjectEntityAsync(projectId);

        if (project is null)
            return NotFound($"Project with ID {projectId} not found");

        var authorizationResult = await _authorizationService.AuthorizeAsync(User, project, "ProjectOwnerOrAdmin");

        if (!authorizationResult.Succeeded)
            return Forbid();

        var availableUsers = await _projectService.GetAvailableUsersToAddAsync(projectId);

        return Ok(ApiResponse<IEnumerable<AvailableUserDto>>.SuccessResponse(availableUsers));
    }

    [HttpPost("{projectId}/members")]
    public async Task<ActionResult> AddMember(int projectId, [FromBody] AddProjectMemberDto addProjectMemberDto)
    {
        var project = await _projectService.GetProjectEntityAsync(projectId);

        if (project is null)
            return NotFound($"Project with ID {projectId} not found");

        var authorizationResult = await _authorizationService.AuthorizeAsync(User, project, "ProjectOwnerOrAdmin");

        if (!authorizationResult.Succeeded)
            return Forbid();

        var userIdOrEmail = addProjectMemberDto.UserId ?? addProjectMemberDto.Email?.Trim();

        if (string.IsNullOrEmpty(userIdOrEmail))
            return BadRequest("Either UserId or Email must be provided");

        var isAdded = await _projectService.AddMemberAsync(projectId, userIdOrEmail);

        if (!isAdded)
            return BadRequest("Failed to add member. Please ensure the user exists and is not already a member.");
        return NoContent();
    }

    [HttpDelete("{projectId}/members/{userId}")]
    public async Task<ActionResult> RemoveMember(int projectId, string userId)
    {
        var project = await _projectService.GetProjectEntityAsync(projectId);

        if (project is null)
            return NotFound($"Project with ID {projectId} not found");

        var authorizationResult = await _authorizationService.AuthorizeAsync(User, project, "ProjectOwnerOrAdmin");

        if (!authorizationResult.Succeeded)
            return Forbid();

        var isRemoved = await _projectService.RemoveMemberAsync(projectId, userId);

        if (!isRemoved)
            return BadRequest("Failed to remove member. Please ensure the user exists or is a member of the project.");

        return NoContent();
    }
}
