using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace TaskManager.WPF.Controls;

/// <summary>
/// Custom control for displaying task priority with color coding
/// </summary>
public partial class PriorityIndicator : UserControl
{
    public static readonly DependencyProperty PriorityProperty =
        DependencyProperty.Register(nameof(Priority), typeof(string), typeof(PriorityIndicator),
            new PropertyMetadata("Medium", OnPriorityChanged));

    public string Priority
    {
        get => (string)GetValue(PriorityProperty);
        set => SetValue(PriorityProperty, value);
    }

    public PriorityIndicator()
    {
        InitializeComponent();
        UpdatePriorityDisplay();
    }

    private static void OnPriorityChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is PriorityIndicator control)
        {
            control.UpdatePriorityDisplay();
        }
    }

    private void UpdatePriorityDisplay()
    {
        var priority = Priority?.ToLower() ?? "medium";
        Brush backgroundBrush;
        string displayText;

        switch (priority)
        {
            case "low":
                backgroundBrush = new SolidColorBrush(Color.FromRgb(149, 165, 166)); // Gray
                displayText = "LOW";
                break;
            case "medium":
                backgroundBrush = new SolidColorBrush(Color.FromRgb(52, 152, 219)); // Blue
                displayText = "MEDIUM";
                break;
            case "high":
                backgroundBrush = new SolidColorBrush(Color.FromRgb(243, 156, 18)); // Orange
                displayText = "HIGH";
                break;
            case "critical":
                backgroundBrush = new SolidColorBrush(Color.FromRgb(231, 76, 60)); // Red
                displayText = "CRITICAL";
                break;
            default:
                backgroundBrush = new SolidColorBrush(Color.FromRgb(149, 165, 166));
                displayText = priority.ToUpper();
                break;
        }

        PriorityBorder.Background = backgroundBrush;
        PriorityText.Text = displayText;
    }
}

