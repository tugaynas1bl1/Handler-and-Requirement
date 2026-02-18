namespace Handler_and_Requirement_for_TaskStatus.Models;
using Handler_and_Requirement_for_TaskStatus.Enums;


public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskStatus Status { get; set; } = TaskStatus.ToDo;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; set; } = null!;

    // foreign key
    public int ProjectId { get; set; }

    // navigation property
    public Project? Project { get; set; } = null!;
}

