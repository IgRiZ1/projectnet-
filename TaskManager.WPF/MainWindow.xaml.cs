using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using TaskManager.Models.Models;
using TaskManager.WPF.Windows;

namespace TaskManager.WPF;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly ApplicationUser _currentUser;
    private readonly List<string> _userRoles;

    public string UserInfo { get; set; }

    public MainWindow(ApplicationUser user, List<string> roles)
    {
        InitializeComponent();
        _currentUser = user;
        _userRoles = roles;
        UserInfo = $"Welcome, {user.FirstName} {user.LastName} ({string.Join(", ", roles)})";
        DataContext = this;

        SetupNavigation();
        LoadDefaultView();
    }

    private void SetupNavigation()
    {
        NavigationTabControl.Items.Clear();

        if (_userRoles.Contains("Admin"))
        {
            AddTab("Dashboard", "Dashboard");
            AddTab("Projects", "Projects");
            AddTab("Tasks", "Tasks");
            AddTab("Clients", "Clients");
            AddTab("Users", "Users");
        }
        else if (_userRoles.Contains("Manager"))
        {
            AddTab("Dashboard", "Dashboard");
            AddTab("Projects", "Projects");
            AddTab("Tasks", "Tasks");
            AddTab("Clients", "Clients");
        }
        else // Employee
        {
            AddTab("My Tasks", "MyTasks");
        }
    }

    private void AddTab(string header, string tag)
    {
        var tabItem = new TabItem
        {
            Header = header,
            Tag = tag,
            Foreground = System.Windows.Media.Brushes.White,
            Background = System.Windows.Media.Brushes.Transparent
        };
        NavigationTabControl.Items.Add(tabItem);
    }

    private void LoadDefaultView()
    {
        if (NavigationTabControl.Items.Count > 0)
        {
            var firstTab = NavigationTabControl.Items[0] as TabItem;
            if (firstTab != null)
            {
                NavigationTabControl.SelectedItem = firstTab;
                LoadContent(firstTab.Tag?.ToString() ?? "");
            }
        }
    }

    private void NavigationTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (NavigationTabControl.SelectedItem is TabItem selectedTab)
        {
            LoadContent(selectedTab.Tag?.ToString() ?? "");
        }
    }

    private void LoadContent(string viewName)
    {
        try
        {
            UserControl? content = null;

            switch (viewName)
            {
                case "Dashboard":
                    content = new Views.DashboardView(_currentUser, _userRoles);
                    break;
                case "Projects":
                    content = new Views.ProjectsView(_currentUser, _userRoles);
                    break;
                case "Tasks":
                    content = new Views.TasksView(_currentUser, _userRoles);
                    break;
                case "Clients":
                    content = new Views.ClientsView(_currentUser, _userRoles);
                    break;
                case "Users":
                    if (_userRoles.Contains("Admin"))
                        content = new Views.UsersView(_currentUser, _userRoles);
                    break;
                case "MyTasks":
                    content = new Views.MyTasksView(_currentUser, _userRoles);
                    break;
            }

            if (content != null)
            {
                ContentArea.Content = content;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading view: {ex.Message}", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        var result = MessageBox.Show("Are you sure you want to logout?", "Logout", 
            MessageBoxButton.YesNo, MessageBoxImage.Question);
        
        if (result == MessageBoxResult.Yes)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}

