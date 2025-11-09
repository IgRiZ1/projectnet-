using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using TaskManager.Models.Data;
using TaskManager.Models.Models;
using TaskManager.WPF.Windows;

namespace TaskManager.WPF.Views;

/// <summary>
/// Interaction logic for ClientsView.xaml
/// </summary>
public partial class ClientsView : UserControl
{
    private readonly ApplicationUser _currentUser;
    private readonly List<string> _userRoles;

    public ClientsView(ApplicationUser user, List<string> roles)
    {
        InitializeComponent();
        _currentUser = user;
        _userRoles = roles;
        LoadClients();
    }

    private void LoadClients()
    {
        try
        {
            using var context = new ApplicationDbContext();

            // Query Syntax - Load clients
            var clients = (from client in context.Clients
                          where !client.IsDeleted
                          select client)
                         .OrderBy(c => c.Name)
                         .ToList();

            ClientsDataGrid.ItemsSource = clients;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading clients: {ex.Message}", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void AddClientButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var window = new AddEditClientWindow();
            if (window.ShowDialog() == true)
            {
                LoadClients();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error adding client: {ex.Message}", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void EditClientButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (ClientsDataGrid.SelectedItem is Client selectedClient)
            {
                var window = new AddEditClientWindow(selectedClient);
                if (window.ShowDialog() == true)
                {
                    LoadClients();
                }
            }
            else
            {
                MessageBox.Show("Please select a client to edit.", "No Selection", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error editing client: {ex.Message}", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void DeleteClientButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (ClientsDataGrid.SelectedItem is Client selectedClient)
            {
                var result = MessageBox.Show(
                    $"Are you sure you want to delete client '{selectedClient.Name}'?",
                    "Confirm Delete",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    using var context = new ApplicationDbContext();
                    var client = context.Clients.Find(selectedClient.Id);
                    if (client != null)
                    {
                        client.IsDeleted = true;
                        client.ModifiedDate = DateTime.UtcNow;
                        context.SaveChanges();
                        LoadClients();
                        MessageBox.Show("Client deleted successfully.", "Success", 
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a client to delete.", "No Selection", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error deleting client: {ex.Message}", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ClientsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // Selection changed handler
    }
}

