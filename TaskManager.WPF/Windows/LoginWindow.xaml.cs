using System.Windows;
using TaskManager.Models.Models;
using TaskManager.WPF.Services;

namespace TaskManager.WPF.Windows;

/// <summary>
/// Interaction logic for LoginWindow.xaml
/// </summary>
public partial class LoginWindow : Window
{
    private readonly AuthService _authService;

    public string Email { get; set; } = string.Empty;

    public LoginWindow()
    {
        InitializeComponent();
        DataContext = this;
        _authService = new AuthService();
    }

    private async void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var email = EmailTextBox.Text.Trim();
            var password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both email and password.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var user = await _authService.LoginAsync(email, password);
            if (user == null)
            {
                MessageBox.Show("Invalid email or password.", "Login Failed", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var roles = await _authService.GetUserRolesAsync(user);
            var mainWindow = new MainWindow(user, roles);
            mainWindow.Show();
            this.Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"An error occurred during login: {ex.Message}", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void RegisterButton_Click(object sender, RoutedEventArgs e)
    {
        var registerWindow = new RegisterWindow();
        registerWindow.ShowDialog();
    }
}

