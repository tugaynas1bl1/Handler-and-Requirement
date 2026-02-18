using Handler_and_Requirement_for_TaskStatus.DTOs;
using Handler_and_Requirement_for_TaskStatus.DTOs.Project_DTOs;
using Handler_and_Requirement_for_TaskStatus.Models;

namespace Handler_and_Requirement_for_TaskStatus.Services.Interfaces;

public interface IProjectService
{
    Task<IEnumerable<ProjectResponseDto>> GetAllForUserAsync(
        string userId, IList<string> roles);
    Task<ProjectResponseDto?> GetByIdAsync(int id);
    Task<Project?> GetProjectEntityAsync(int id);
    Task<ProjectResponseDto> CreateAsync(CreateProjectDto project, string ownerId);
    Task<ProjectResponseDto?> UpdateAsync(int id, UpdateProjectDto project);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<ProjectMemberResponseDto>> GetMembersAsync(int projectId);
    Task<IEnumerable<AvailableUserDto>> GetAvailableUsersToAddAsync(int projectId);
    Task<bool> AddMemberAsync(int projectId, string userIdOrEmail);
    Task<bool> RemoveMemberAsync(int projectId, string userId);
}
