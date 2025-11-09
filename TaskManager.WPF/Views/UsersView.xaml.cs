using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TaskManager.Models.Data;
using TaskManager.Models.Models;
using TaskManager.WPF.Windows;

namespace TaskManager.WPF.Views;

/// <summary>
/// Interaction logic for UsersView.xaml
/// </summary>
public partial class UsersView : UserControl
{
    private readonly ApplicationUser _currentUser;
    private readonly List<string> _userRoles;
    private readonly UserManager<ApplicationUser> _userManager;

    public UsersView(ApplicationUser user, List<string> roles)
    {
        InitializeComponent();
        _currentUser = user;
        _userRoles = roles;

        var context = new ApplicationDbContext();
        var userStore = new UserStore<ApplicationUser>(context);
        _userManager = new UserManager<ApplicationUser>(
            userStore,
            null,
            new PasswordHasher<ApplicationUser>(),
            new[] { new UserValidator<ApplicationUser>() },
            new[] { new PasswordValidator<ApplicationUser>() },
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            null,
            null);

        LoadUsers();
    }

    private async void LoadUsers()
    {
        try
        {
            using var context = new ApplicationDbContext();

            // Method Syntax - Load users with roles
            var users = context.Users
                .Where(u => !u.IsDeleted)
                .ToList();

            var userList = new List<UserViewModel>();
            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                userList.Add(new UserViewModel
                {
                    Id = u.Id,
                    Email = u.Email ?? "",
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Department = u.Department,
                    LockoutEnabled = u.LockoutEnabled,
                    Roles = string.Join(", ", roles)
                });
            }

            UsersDataGrid.ItemsSource = userList;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading users: {ex.Message}", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ManageUserButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (UsersDataGrid.SelectedItem is UserViewModel selectedUser)
            {
                var window = new UserManagementWindow(selectedUser.Id, _userManager);
                if (window.ShowDialog() == true)
                {
                    LoadUsers();
                }
            }
            else
            {
                MessageBox.Show("Please select a user to manage.", "No Selection", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error managing user: {ex.Message}", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void BlockUserButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (UsersDataGrid.SelectedItem is UserViewModel selectedUser)
            {
                var result = MessageBox.Show(
                    $"Are you sure you want to block/unblock user '{selectedUser.Email}'?",
                    "Confirm Action",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    var user = await _userManager.FindByIdAsync(selectedUser.Id);
                    if (user != null)
                    {
                        user.LockoutEnabled = !user.LockoutEnabled;
                        if (user.LockoutEnabled)
                        {
                            user.LockoutEnd = DateTimeOffset.UtcNow.AddYears(100);
                        }
                        else
                        {
                            user.LockoutEnd = null;
                        }
                        await _userManager.UpdateAsync(user);
                        LoadUsers();
                        MessageBox.Show("User status updated successfully.", "Success", 
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a user to block/unblock.", "No Selection", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error blocking user: {ex.Message}", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void UsersDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // Selection changed handler
    }
}

public class UserViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public bool LockoutEnabled { get; set; }
    public string Roles { get; set; } = string.Empty;
}

