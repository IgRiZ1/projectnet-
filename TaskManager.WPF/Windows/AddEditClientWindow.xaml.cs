using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using TaskManager.Models.Data;
using TaskManager.Models.Models;

namespace TaskManager.WPF.Windows;

/// <summary>
/// Interaction logic for AddEditClientWindow.xaml
/// </summary>
public partial class AddEditClientWindow : Window, INotifyPropertyChanged
{
    private readonly Client? _client;
    private string _name = string.Empty;
    private string _email = string.Empty;
    private string _phone = string.Empty;
    private string _address = string.Empty;

    public string WindowTitle => _client == null ? "Add New Client" : "Edit Client";

    public string Name
    {
        get => _name;
        set { _name = value; OnPropertyChanged(); }
    }

    public string Email
    {
        get => _email;
        set { _email = value; OnPropertyChanged(); }
    }

    public string Phone
    {
        get => _phone;
        set { _phone = value; OnPropertyChanged(); }
    }

    public string Address
    {
        get => _address;
        set { _address = value; OnPropertyChanged(); }
    }

    public AddEditClientWindow(Client? client = null)
    {
        InitializeComponent();
        DataContext = this;
        _client = client;

        if (client != null)
        {
            Name = client.Name;
            Email = client.Email;
            Phone = client.Phone;
            Address = client.Address;
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                MessageBox.Show("Please enter a client name.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var context = new ApplicationDbContext();

            if (_client == null)
            {
                // Create new client
                var newClient = new Client
                {
                    Name = Name,
                    Email = Email,
                    Phone = Phone,
                    Address = Address,
                    IsDeleted = false,
                    CreatedDate = DateTime.UtcNow
                };

                context.Clients.Add(newClient);
            }
            else
            {
                // Update existing client
                var client = context.Clients.Find(_client.Id);
                if (client != null)
                {
                    client.Name = Name;
                    client.Email = Email;
                    client.Phone = Phone;
                    client.Address = Address;
                    client.ModifiedDate = DateTime.UtcNow;
                }
            }

            context.SaveChanges();
            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error saving client: {ex.Message}", "Error", 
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

