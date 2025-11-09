using System.Windows;
using Microsoft.EntityFrameworkCore;
using TaskManager.Models.Data;
using TaskManager.WPF.Windows;

namespace TaskManager.WPF;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Ensure database is created
        try
        {
            using var context = new ApplicationDbContext();
            context.Database.EnsureCreated();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Database initialization error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        // Show login window
        var loginWindow = new LoginWindow();
        loginWindow.Show();
    }
}

