namespace TaskManager.Models.Models;

/// <summary>
/// Task model representing individual work items
/// </summary>
public class Task
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int ProjectId { get; set; }
    public string? AssignedToUserId { get; set; }
    public string Priority { get; set; } = "Medium"; // Low, Medium, High, Critical
    public DateTime? DueDate { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, InProgress, Completed, Cancelled
    public bool IsCompleted { get; set; } = false;
    public bool IsDeleted { get; set; } = false;
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? ModifiedDate { get; set; }

    // Navigation properties
    public virtual Project Project { get; set; } = null!;
    public virtual ApplicationUser? AssignedToUser { get; set; }
}

