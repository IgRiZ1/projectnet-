using System.Text.RegularExpressions;
using System.Windows;
using TaskManager.Models.Models;
using TaskManager.WPF.Services;

namespace TaskManager.WPF.Windows;

/// <summary>
/// Interaction logic for RegisterWindow.xaml
/// </summary>
public partial class RegisterWindow : Window
{
    private readonly AuthService _authService;

    public RegisterWindow()
    {
        InitializeComponent();
        _authService = new AuthService();
    }

    private async void RegisterButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var firstName = FirstNameTextBox.Text.Trim();
            var lastName = LastNameTextBox.Text.Trim();
            var email = EmailTextBox.Text.Trim();
            var department = DepartmentTextBox.Text.Trim();
            var password = PasswordBox.Password;
            var confirmPassword = ConfirmPasswordBox.Password;

            // Validation
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                MessageBox.Show("Please enter both first and last name.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(email) || !IsValidEmail(email))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Check if user already exists
            var userExists = await _authService.UserExistsAsync(email);
            if (userExists)
            {
                MessageBox.Show("A user with this email already exists.", "Registration Failed", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Create new user
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                Department = department,
                EmailConfirmed = true,
                IsDeleted = false,
                CreatedDate = DateTime.UtcNow
            };

            var result = await _authService.RegisterAsync(user, password);
            if (result.Succeeded)
            {
                MessageBox.Show("Registration successful! You can now login.", "Success", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            else
            {
                var errors = string.Join("\n", result.Errors.Select(e => e.Description));
                MessageBox.Show($"Registration failed:\n{errors}", "Registration Failed", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"An error occurred during registration: {ex.Message}", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        this.Close();
    }

    private bool IsValidEmail(string email)
    {
        try
        {
            var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            return regex.IsMatch(email);
        }
        catch
        {
            return false;
        }
    }
}

