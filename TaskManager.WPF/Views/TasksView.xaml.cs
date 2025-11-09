using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using TaskManager.Models.Data;
using TaskManager.Models.Models;
using TaskManager.WPF.Windows;

namespace TaskManager.WPF.Views;

/// <summary>
/// Interaction logic for TasksView.xaml
/// </summary>
public partial class TasksView : UserControl
{
    private readonly ApplicationUser _currentUser;
    private readonly List<string> _userRoles;

    public TasksView(ApplicationUser user, List<string> roles)
    {
        InitializeComponent();
        _currentUser = user;
        _userRoles = roles;
        LoadTasks();
    }

    private void LoadTasks()
    {
        try
        {
            using var context = new ApplicationDbContext();

            // Method Syntax - Load tasks with related data
            var tasks = context.Tasks
                .Where(t => !t.IsDeleted)
                .Include(t => t.Project)
                .Include(t => t.AssignedToUser)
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

    private void AddTaskButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var window = new AddEditTaskWindow();
            if (window.ShowDialog() == true)
            {
                LoadTasks();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error adding task: {ex.Message}", "Error", 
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
                    LoadTasks();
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

    private void DeleteTaskButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (TasksDataGrid.SelectedItem is Task selectedTask)
            {
                var result = MessageBox.Show(
                    $"Are you sure you want to delete task '{selectedTask.Title}'?",
                    "Confirm Delete",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    using var context = new ApplicationDbContext();
                    var task = context.Tasks.Find(selectedTask.Id);
                    if (task != null)
                    {
                        task.IsDeleted = true;
                        task.ModifiedDate = DateTime.UtcNow;
                        context.SaveChanges();
                        LoadTasks();
                        MessageBox.Show("Task deleted successfully.", "Success", 
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a task to delete.", "No Selection", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error deleting task: {ex.Message}", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void TasksDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // Selection changed handler
    }
}

