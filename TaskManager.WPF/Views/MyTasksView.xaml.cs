using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using TaskManager.Models.Data;
using TaskManager.Models.Models;
using TaskManager.WPF.Windows;

namespace TaskManager.WPF.Views;

/// <summary>
/// Interaction logic for MyTasksView.xaml
/// </summary>
public partial class MyTasksView : UserControl
{
    private readonly ApplicationUser _currentUser;
    private readonly List<string> _userRoles;

    public MyTasksView(ApplicationUser user, List<string> roles)
    {
        InitializeComponent();
        _currentUser = user;
        _userRoles = roles;
        LoadMyTasks();
    }

    private void LoadMyTasks()
    {
        try
        {
            using var context = new ApplicationDbContext();

            // Query Syntax - Load only tasks assigned to current user
            var tasks = (from task in context.Tasks
                        where !task.IsDeleted && task.AssignedToUserId == _currentUser.Id
                        select task)
                       .Include(t => t.Project)
                       .OrderByDescending(t => t.CreatedDate)
                       .ToList();

            TasksDataGrid.ItemsSource = tasks;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading tasks: {ex.Message}", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void EditTaskButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (TasksDataGrid.SelectedItem is Task selectedTask)
            {
                var window = new AddEditTaskWindow(selectedTask);
                if (window.ShowDialog() == true)
                {
                    LoadMyTasks();
                }
            }
            else
            {
                MessageBox.Show("Please select a task to edit.", "No Selection", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error editing task: {ex.Message}", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void TasksDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // Selection changed handler
    }
}

