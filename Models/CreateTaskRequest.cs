using System.ComponentModel.DataAnnotations;

namespace TaskManager.Models;

public class CreateTaskRequest
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Title { get; set; } = String.Empty;
    [MaxLength(1000)]
    public string? Description { get; set; }
}