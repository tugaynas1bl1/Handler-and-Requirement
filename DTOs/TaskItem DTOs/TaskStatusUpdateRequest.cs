namespace Handler_and_Requirement_for_TaskStatus.TaskItem_DTOs;
using Handler_and_Requirement_for_TaskStatus.Enums;

public class TaskStatusUpdateRequest
{
    public TaskStatus Status { get; set; } = TaskStatus.ToDo;
}
