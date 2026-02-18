using Handler_and_Requirement_for_TaskStatus.Enums;
namespace Handler_and_Requirement_for_TaskStatus.DTOs;
using Handler_and_Requirement_for_TaskStatus.Enums;

public class UpdateTaskItemDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Priority {  get; set; } = string.Empty;
    public TaskStatus Status { get; set; }
}

