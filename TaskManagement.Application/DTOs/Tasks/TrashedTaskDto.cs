namespace TaskManagement.Application.DTOs;

public record TrashedTaskDto
{
    public int TaskId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public TaskPriority Priority { get; set; }

    public string ColumnName { get; set; } = string.Empty;

    public DateOnly? DueDate { get; set; }

    public DateTime DeletedAt { get; set; }
}