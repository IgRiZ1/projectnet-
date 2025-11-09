using System.Windows;
using Microsoft.AspNetCore.Identity;
using TaskManager.Models.Models;

namespace TaskManager.WPF.Windows;

/// <summary>
/// Interaction logic for UserManagementWindow.xaml
/// </summary>
public partial class UserManagementWindow : Window
{
    private readonly string _userId;
    private readonly UserManager<ApplicationUser> _userManager;
    private ApplicationUser? _user;

    public UserManagementWindow(string userId, UserManager<ApplicationUser> userManager)
    {
        InitializeComponent();
        _userId = userId;
        _userManager = userManager;
        LoadUserData();
    }

    private async void LoadUserData()
    {
        try
        {
            _user = await _userManager.FindByIdAsync(_userId);
            if (_user == null)
            {
                MessageBox.Show("User not found.", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
                return;
            }

            EmailTextBox.Text = _user.Email ?? "";

            // Load all available roles
            var allRoles = new List<string> { "Admin", "Manager", "Employee" };
            RolesListBox.ItemsSource = allRoles;

            // Load user's current roles
            var userRoles = await _userManager.GetRolesAsync(_user);
            var selectedItems = new List<string>();
            foreach (string role in allRoles)
            {
                if (userRoles.Contains(role))
                {
                    selectedItems.Add(role);
                }
            }

            // Select roles in ListBox
            foreach (string role in selectedItems)
            {
                var index = allRoles.IndexOf(role);
                if (index >= 0)
                {
                    RolesListBox.SelectedItems.Add(allRoles[index]);
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading user data: {ex.Message}", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (_user == null) return;

            var selectedRoles = RolesListBox.SelectedItems.Cast<string>().ToList();
            var currentRoles = await _userManager.GetRolesAsync(_user);

            // Remove roles that are not selected
            var rolesToRemove = currentRoles.Except(selectedRoles).ToList();
            if (rolesToRemove.Any())
            {
                await _userManager.RemoveFromRolesAsync(_user, rolesToRemove);
            }

            // Add roles that are selected but not currently assigned
            var rolesToAdd = selectedRoles.Except(currentRoles).ToList();
            if (rolesToAdd.Any())
            {
                await _userManager.AddToRolesAsync(_user, rolesToAdd);
            }

            MessageBox.Show("User roles updated successfully.", "Success", 
                MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error updating user roles: {ex.Message}", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}

