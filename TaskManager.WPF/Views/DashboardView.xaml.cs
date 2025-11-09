using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using TaskManager.Models.Data;
using TaskManager.Models.Models;

namespace TaskManager.WPF.Views;

/// <summary>
/// Interaction logic for DashboardView.xaml
/// </summary>
public partial class DashboardView : UserControl
{
    private readonly ApplicationUser _currentUser;
    private readonly List<string> _userRoles;

    public DashboardView(ApplicationUser user, List<string> roles)
    {
        InitializeComponent();
        _currentUser = user;
        _userRoles = roles;
        LoadDashboardData();
    }

    private void LoadDashboardData()
    {
        try
        {
            using var context = new ApplicationDbContext();

            // Query Syntax - Get total projects
            var totalProjects = (from project in context.Projects
                                where !project.IsDeleted
                                select project).Count();

            // Method Syntax - Get total tasks
            var totalTasks = context.Tasks
                .Where(t => !t.IsDeleted)
                .Count();

            // Method Syntax - Get completed tasks
            var completedTasks = context.Tasks
                .Where(t => !t.IsDeleted && t.IsCompleted)
                .Count();

            // Query Syntax - Get pending tasks
            var pendingTasks = (from task in context.Tasks
                               where !task.IsDeleted && !task.IsCompleted
                               select task).Count();

            TotalProjectsText.Text = totalProjects.ToString();
            TotalTasksText.Text = totalTasks.ToString();
            CompletedTasksText.Text = completedTasks.ToString();
            PendingTasksText.Text = pendingTasks.ToString();
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"Error loading dashboard: {ex.Message}", "Error", 
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
        }
    }
}

