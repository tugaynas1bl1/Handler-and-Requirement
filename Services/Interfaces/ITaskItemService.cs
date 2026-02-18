using Handler_and_Requirement_for_TaskStatus.Common;
using Handler_and_Requirement_for_TaskStatus.DTOs;
using Handler_and_Requirement_for_TaskStatus.Models;
using Handler_and_Requirement_for_TaskStatus.TaskItem_DTOs;

namespace Handler_and_Requirement_for_TaskStatus.Services.Interfaces;

public interface ITaskItemService
{
    Task<IEnumerable<TaskItemResponseDto>> GetAllAsync();
    Task<IEnumerable<TaskItemResponseDto>> GetByProjectIdAsync(int projectId);
    Task<TaskItemResponseDto?> GetByIdAsync(int id);
    Task<PagedResult<TaskItemResponseDto>> GetPagedAsync(TaskItemQueryParams queryParams);
    Task<TaskItemResponseDto?> CreateAsync(CreateTaskItemDto taskItemDto);
    Task<TaskItemResponseDto?> UpdateAsync(int id, UpdateTaskItemDto taskItemDto);
    Task<TaskItemResponseDto?> UpdateStatusAsync(int id, TaskStatusUpdateRequest statusRequest);
    Task<bool> DeleteAsync(int id);
    Task<TaskItem?> GetTaskEntityAsync(int id);

}
