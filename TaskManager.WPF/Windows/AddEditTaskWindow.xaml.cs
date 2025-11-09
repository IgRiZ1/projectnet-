using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using TaskManager.Models.Data;
using TaskManager.Models.Models;

namespace TaskManager.WPF.Windows;

/// <summary>
/// Interaction logic for AddEditTaskWindow.xaml
/// </summary>
public partial class AddEditTaskWindow : Window, INotifyPropertyChanged
{
    private readonly Task? _task;
    private string _title = string.Empty;
    private string _description = string.Empty;
    private int _projectId;
    private string? _assignedToUserId;
    private string _priority = "Medium";
    private string _status = "Pending";
    private DateTime? _dueDate;
    private bool _isCompleted;

    public string WindowTitle => _task == null ? "Add New Task" : "Edit Task";

    public string TaskTitle
    {
        get => _title;
        set { _title = value; OnPropertyChanged(); }
    }

    public string Description
    {
        get => _description;
        set { _description = value; OnPropertyChanged(); }
    }

    public int ProjectId
    {
        get => _projectId;
        set { _projectId = value; OnPropertyChanged(); }
    }

    public string? AssignedToUserId
    {
        get => _assignedToUserId;
        set { _assignedToUserId = value; OnPropertyChanged(); }
    }

    public string Priority
    {
        get => _priority;
        set { _priority = value; OnPropertyChanged(); }
    }

    public string Status
    {
        get => _status;
        set { _status = value; OnPropertyChanged(); }
    }

    public DateTime? DueDate
    {
        get => _dueDate;
        set { _dueDate = value; OnPropertyChanged(); }
    }

    public bool IsCompleted
    {
        get => _isCompleted;
        set { _isCompleted = value; OnPropertyChanged(); }
    }

    public AddEditTaskWindow(Task? task = null)
    {
        InitializeComponent();
        DataContext = this;
        _task = task;

        if (task != null)
        {
            TaskTitle = task.Title;
            Description = task.Description;
            ProjectId = task.ProjectId;
            AssignedToUserId = task.AssignedToUserId;
            Priority = task.Priority;
            Status = task.Status;
            DueDate = task.DueDate;
            IsCompleted = task.IsCompleted;
        }

        LoadProjects();
        LoadUsers();
        SetComboBoxSelections();
    }

    private void LoadProjects()
    {
        try
        {
            using var context = new ApplicationDbContext();

            // Query Syntax - Load projects
            var projects = (from project in context.Projects
                           where !project.IsDeleted
                           select project)
                          .OrderBy(p => p.Name)
                          .ToList();

            ProjectComboBox.ItemsSource = projects;

            if (_task != null && _task.ProjectId > 0)
            {
                ProjectComboBox.SelectedValue = _task.ProjectId;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading projects: {ex.Message}", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void LoadUsers()
    {
        try
        {
            using var context = new ApplicationDbContext();

            // Method Syntax - Load users
            var users = context.Users
                .Where(u => !u.IsDeleted)
                .Select(u => new { u.Id, FullName = $"{u.FirstName} {u.LastName}" })
                .OrderBy(u => u.FullName)
                .ToList();

            UserComboBox.ItemsSource = users;

            if (_task != null && !string.IsNullOrEmpty(_task.AssignedToUserId))
            {
                UserComboBox.SelectedValue = _task.AssignedToUserId;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading users: {ex.Message}", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void SetComboBoxSelections()
    {
        // Set Priority
        foreach (ComboBoxItem item in PriorityComboBox.Items)
        {
            if (item.Content.ToString() == Priority)
            {
                PriorityComboBox.SelectedItem = item;
                break;
            }
        }

        // Set Status
        foreach (ComboBoxItem item in StatusComboBox.Items)
        {
            if (item.Content.ToString() == Status)
            {
                StatusComboBox.SelectedItem = item;
                break;
            }
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(TaskTitle))
            {
                MessageBox.Show("Please enter a task title.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (ProjectId <= 0)
            {
                MessageBox.Show("Please select a project.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Get selected values from ComboBoxes
            if (PriorityComboBox.SelectedItem is ComboBoxItem priorityItem)
            {
                Priority = priorityItem.Content.ToString() ?? "Medium";
            }

            if (StatusComboBox.SelectedItem is ComboBoxItem statusItem)
            {
                Status = statusItem.Content.ToString() ?? "Pending";
            }

            using var context = new ApplicationDbContext();

            if (_task == null)
            {
                // Create new task
                var newTask = new Task
                {
                    Title = TaskTitle,
                    Description = Description,
                    ProjectId = ProjectId,
                    AssignedToUserId = string.IsNullOrWhiteSpace(AssignedToUserId) ? null : AssignedToUserId,
                    Priority = Priority,
                    Status = Status,
                    DueDate = DueDate,
                    IsCompleted = IsCompleted,
                    IsDeleted = false,
                    CreatedDate = DateTime.UtcNow
                };

                context.Tasks.Add(newTask);
            }
            else
            {
                // Update existing task
                var task = context.Tasks.Find(_task.Id);
                if (task != null)
                {
                    task.Title = TaskTitle;
                    task.Description = Description;
                    task.ProjectId = ProjectId;
                    task.AssignedToUserId = string.IsNullOrWhiteSpace(AssignedToUserId) ? null : AssignedToUserId;
                    task.Priority = Priority;
                    task.Status = Status;
                    task.DueDate = DueDate;
                    task.IsCompleted = IsCompleted;
                    task.ModifiedDate = DateTime.UtcNow;
                }
            }

            context.SaveChanges();
            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error saving task: {ex.Message}", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

