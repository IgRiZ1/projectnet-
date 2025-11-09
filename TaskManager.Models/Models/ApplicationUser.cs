using Microsoft.AspNetCore.Identity;

namespace TaskManager.Models.Models;

/// <summary>
/// Custom user class extending IdentityUser with additional business properties
/// </summary>
public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public bool IsDeleted { get; set; } = false;
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? ModifiedDate { get; set; }

    // Navigation properties
    public virtual ICollection<Task> AssignedTasks { get; set; } = new List<Task>();
}

