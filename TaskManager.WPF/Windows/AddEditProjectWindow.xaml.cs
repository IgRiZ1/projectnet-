using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using TaskManager.Models.Data;
using TaskManager.Models.Models;

namespace TaskManager.WPF.Windows;

/// <summary>
/// Interaction logic for AddEditProjectWindow.xaml
/// </summary>
public partial class AddEditProjectWindow : Window, INotifyPropertyChanged
{
    private readonly Project? _project;
    private string _name = string.Empty;
    private string _description = string.Empty;
    private int _clientId;
    private DateTime _startDate = DateTime.Today;
    private DateTime? _endDate;

    public string WindowTitle => _project == null ? "Add New Project" : "Edit Project";

    public string Name
    {
        get => _name;
        set { _name = value; OnPropertyChanged(); }
    }

    public string Description
    {
        get => _description;
        set { _description = value; OnPropertyChanged(); }
    }

    public int ClientId
    {
        get => _clientId;
        set { _clientId = value; OnPropertyChanged(); }
    }

    public DateTime StartDate
    {
        get => _startDate;
        set { _startDate = value; OnPropertyChanged(); }
    }

    public DateTime? EndDate
    {
        get => _endDate;
        set { _endDate = value; OnPropertyChanged(); }
    }

    public AddEditProjectWindow(Project? project = null)
    {
        InitializeComponent();
        DataContext = this;
        _project = project;

        if (project != null)
        {
            Name = project.Name;
            Description = project.Description;
            ClientId = project.ClientId;
            StartDate = project.StartDate;
            EndDate = project.EndDate;
        }

        LoadClients();
    }

    private void LoadClients()
    {
        try
        {
            using var context = new ApplicationDbContext();

            // Method Syntax - Load clients
            var clients = context.Clients
                .Where(c => !c.IsDeleted)
                .OrderBy(c => c.Name)
                .ToList();

            ClientComboBox.ItemsSource = clients;

            if (_project != null && _project.ClientId > 0)
            {
                ClientComboBox.SelectedValue = _project.ClientId;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading clients: {ex.Message}", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                MessageBox.Show("Please enter a project name.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (ClientId <= 0)
            {
                MessageBox.Show("Please select a client.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var context = new ApplicationDbContext();

            if (_project == null)
            {
                // Create new project
                var newProject = new Project
                {
                    Name = Name,
                    Description = Description,
                    ClientId = ClientId,
                    StartDate = StartDate,
                    EndDate = EndDate,
                    IsDeleted = false,
                    CreatedDate = DateTime.UtcNow
                };

                context.Projects.Add(newProject);
            }
            else
            {
                // Update existing project
                var project = context.Projects.Find(_project.Id);
                if (project != null)
                {
                    project.Name = Name;
                    project.Description = Description;
                    project.ClientId = ClientId;
                    project.StartDate = StartDate;
                    project.EndDate = EndDate;
                    project.ModifiedDate = DateTime.UtcNow;
                }
            }

            context.SaveChanges();
            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error saving project: {ex.Message}", "Error", 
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

