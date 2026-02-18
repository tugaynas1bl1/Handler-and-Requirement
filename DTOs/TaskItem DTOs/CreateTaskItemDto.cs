using Handler_and_Requirement_for_TaskStatus.Enums;

namespace Handler_and_Requirement_for_TaskStatus.DTOs;

public class CreateTaskItemDto
{
    public string Title { get; set; }
    public string Description { get; set; }
    public TaskPriority Priority { get; set; }
    public int ProjectId { get; set; }
}
