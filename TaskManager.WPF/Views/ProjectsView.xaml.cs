using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using TaskManager.Models.Data;
using TaskManager.Models.Models;
using TaskManager.WPF.Windows;

namespace TaskManager.WPF.Views;

/// <summary>
/// Interaction logic for ProjectsView.xaml
/// </summary>
public partial class ProjectsView : UserControl
{
    private readonly ApplicationUser _currentUser;
    private readonly List<string> _userRoles;

    public ProjectsView(ApplicationUser user, List<string> roles)
    {
        InitializeComponent();
        _currentUser = user;
        _userRoles = roles;
        LoadProjects();
    }

    private void LoadProjects()
    {
        try
        {
            using var context = new ApplicationDbContext();

            // Query Syntax - Load projects with clients
            var projects = (from project in context.Projects
                           where !project.IsDeleted
                           select project)
                          .Include(p => p.Client)
                          .ToList();

            ProjectsDataGrid.ItemsSource = projects;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading projects: {ex.Message}", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void AddProjectButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var window = new AddEditProjectWindow();
            if (window.ShowDialog() == true)
            {
                LoadProjects();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error adding project: {ex.Message}", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void EditProjectButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (ProjectsDataGrid.SelectedItem is Project selectedProject)
            {
                var window = new AddEditProjectWindow(selectedProject);
                if (window.ShowDialog() == true)
                {
                    LoadProjects();
                }
            }
            else
            {
                MessageBox.Show("Please select a project to edit.", "No Selection", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error editing project: {ex.Message}", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void DeleteProjectButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (ProjectsDataGrid.SelectedItem is Project selectedProject)
            {
                var result = MessageBox.Show(
                    $"Are you sure you want to delete project '{selectedProject.Name}'?",
                    "Confirm Delete",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    using var context = new ApplicationDbContext();
                    var project = context.Projects.Find(selectedProject.Id);
                    if (project != null)
                    {
                        project.IsDeleted = true;
                        project.ModifiedDate = DateTime.UtcNow;
                        context.SaveChanges();
                        LoadProjects();
                        MessageBox.Show("Project deleted successfully.", "Success", 
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a project to delete.", "No Selection", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error deleting project: {ex.Message}", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ProjectsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // Selection changed handler
    }
}

