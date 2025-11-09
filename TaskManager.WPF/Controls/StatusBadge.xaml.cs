using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace TaskManager.WPF.Controls;

/// <summary>
/// Custom control for displaying task status with color coding
/// </summary>
public partial class StatusBadge : UserControl
{
    public static readonly DependencyProperty StatusProperty =
        DependencyProperty.Register(nameof(Status), typeof(string), typeof(StatusBadge),
            new PropertyMetadata("Pending", OnStatusChanged));

    public string Status
    {
        get => (string)GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    public StatusBadge()
    {
        InitializeComponent();
        UpdateStatusDisplay();
    }

    private static void OnStatusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is StatusBadge control)
        {
            control.UpdateStatusDisplay();
        }
    }

    private void UpdateStatusDisplay()
    {
        var status = Status?.ToLower() ?? "pending";
        Brush backgroundBrush;
        string displayText;

        switch (status)
        {
            case "pending":
                backgroundBrush = new SolidColorBrush(Color.FromRgb(149, 165, 166)); // Gray
                displayText = "PENDING";
                break;
            case "inprogress":
                backgroundBrush = new SolidColorBrush(Color.FromRgb(52, 152, 219)); // Blue
                displayText = "IN PROGRESS";
                break;
            case "completed":
                backgroundBrush = new SolidColorBrush(Color.FromRgb(39, 174, 96)); // Green
                displayText = "COMPLETED";
                break;
            case "cancelled":
                backgroundBrush = new SolidColorBrush(Color.FromRgb(231, 76, 60)); // Red
                displayText = "CANCELLED";
                break;
            default:
                backgroundBrush = new SolidColorBrush(Color.FromRgb(149, 165, 166));
                displayText = status.ToUpper();
                break;
        }

        StatusBorder.Background = backgroundBrush;
        StatusText.Text = displayText;
    }
}

