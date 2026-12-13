namespace TaskManager.Models;

public class TaskItem
{
    public  int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskItemStatus Status { get; set; } = TaskItemStatus.New;
    public DateTime CreatedAt { get; set; }
}