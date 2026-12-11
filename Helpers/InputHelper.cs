using System.Windows;
using System.Windows.Controls;

namespace EazXPanel.Helpers;

public static class InputHelper
{
    public static readonly DependencyProperty PlaceholderProperty =
        DependencyProperty.RegisterAttached(
            "Placeholder",
            typeof(string),
            typeof(InputHelper),
            new PropertyMetadata(string.Empty));

    public static string GetPlaceholder(DependencyObject obj) => (string)obj.GetValue(PlaceholderProperty);
    public static void SetPlaceholder(DependencyObject obj, string value) => obj.SetValue(PlaceholderProperty, value);

    public static readonly DependencyProperty HasTextProperty =
        DependencyProperty.RegisterAttached(
            "HasText",
            typeof(bool),
            typeof(InputHelper),
            new PropertyMetadata(false));

    public static bool GetHasText(DependencyObject obj) => (bool)obj.GetValue(HasTextProperty);
    public static void SetHasText(DependencyObject obj, bool value) => obj.SetValue(HasTextProperty, value);

    public static readonly DependencyProperty MonitorPasswordProperty =
        DependencyProperty.RegisterAttached(
            "MonitorPassword",
            typeof(bool),
            typeof(InputHelper),
            new PropertyMetadata(false, OnMonitorPasswordChanged));

    public static bool GetMonitorPassword(DependencyObject obj) => (bool)obj.GetValue(MonitorPasswordProperty);
    public static void SetMonitorPassword(DependencyObject obj, bool value) => obj.SetValue(MonitorPasswordProperty, value);

    private static void OnMonitorPasswordChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not PasswordBox pb) return;

        if ((bool)e.NewValue)
        {
            pb.PasswordChanged += OnPasswordChanged;
            SetHasText(pb, pb.Password.Length > 0);
        }
        else
        {
            pb.PasswordChanged -= OnPasswordChanged;
        }
    }

    private static void OnPasswordChanged(object sender, RoutedEventArgs e)
    {
        if (sender is PasswordBox pb)
        {
            SetHasText(pb, pb.Password.Length > 0);
        }
    }
}
