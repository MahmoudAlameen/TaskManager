using TaskManager.Domain.Shared;

namespace TaskManager.Application.DTOs.TaskItems;

public class TaskItemDto
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public TaskItemStatus Status { get; set; }

    public DateTime? DueDate { get; set; }

    public int ProjectId { get; set; }
}