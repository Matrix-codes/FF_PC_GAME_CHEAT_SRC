using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace EazXPanel.Controls;

public partial class ToggleCard : UserControl
{
    private bool _isHovered;

    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(ToggleCard), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty IsCheckedProperty =
        DependencyProperty.Register(
            nameof(IsChecked),
            typeof(bool),
            typeof(ToggleCard),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnIsCheckedChanged));

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public bool IsChecked
    {
        get => (bool)GetValue(IsCheckedProperty);
        set => SetValue(IsCheckedProperty, value);
    }

    public event EventHandler<bool>? Toggled;

    public ToggleCard()
    {
        InitializeComponent();
        ApplyVisualState(animate: false);
    }

    private static void OnIsCheckedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is ToggleCard card)
        {
            card.ApplyVisualState(animate: true);
        }
    }

    private void OnCardMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        IsChecked = !IsChecked;
        Toggled?.Invoke(this, IsChecked);
    }

    private void OnCardMouseEnter(object sender, MouseEventArgs e)
    {
        _isHovered = true;
        if (!IsChecked)
        {
            AnimateColor(CardBorderBrush, Color.FromRgb(0x36, 0x36, 0x44), 120);
            AnimateColor(CardBgBrush, Color.FromRgb(0x16, 0x16, 0x1B), 120);
        }
    }

    private void OnCardMouseLeave(object sender, MouseEventArgs e)
    {
        _isHovered = false;
        if (!IsChecked)
        {
            AnimateColor(CardBorderBrush, Color.FromRgb(0x20, 0x20, 0x28), 140);
            AnimateColor(CardBgBrush, Color.FromRgb(0x11, 0x11, 0x15), 140);
        }
    }

    private void ApplyVisualState(bool animate)
    {
        int durationMs = animate ? 180 : 0;

        if (IsChecked)
        {
            AnimateColor(CardBgBrush, Color.FromRgb(0x23, 0x0A, 0x0D), durationMs);
            AnimateColor(CardBorderBrush, Color.FromRgb(0xA6, 0x1E, 0x25), durationMs);
            AnimateColor(DotBrush, Color.FromRgb(0xF0, 0x2E, 0x36), durationMs);
            AnimateColor(TitleBrush, Color.FromRgb(0xFF, 0xFF, 0xFF), durationMs);
            AnimateColor(TrackBrush, Color.FromRgb(0xC8, 0x20, 0x27), durationMs);
            AnimateColor(TrackBorderBrush, Color.FromRgb(0xE0, 0x32, 0x3A), durationMs);
            AnimateColor(ThumbBrush, Color.FromRgb(0xFF, 0xFF, 0xFF), durationMs);
            AnimateDouble(ThumbTransform, TranslateTransform.XProperty, 17.0, durationMs);
            AnimateDouble(DotHalo, OpacityProperty, 1.0, durationMs);
        }
        else
        {
            var bg = _isHovered ? Color.FromRgb(0x16, 0x16, 0x1B) : Color.FromRgb(0x11, 0x11, 0x15);
            var border = _isHovered ? Color.FromRgb(0x36, 0x36, 0x44) : Color.FromRgb(0x20, 0x20, 0x28);
            AnimateColor(CardBgBrush, bg, durationMs);
            AnimateColor(CardBorderBrush, border, durationMs);
            AnimateColor(DotBrush, Color.FromRgb(0x63, 0x26, 0x2B), durationMs);
            AnimateColor(TitleBrush, Color.FromRgb(0xC6, 0xC6, 0xD0), durationMs);
            AnimateColor(TrackBrush, Color.FromRgb(0x24, 0x24, 0x2C), durationMs);
            AnimateColor(TrackBorderBrush, Color.FromRgb(0x33, 0x33, 0x3E), durationMs);
            AnimateColor(ThumbBrush, Color.FromRgb(0x9A, 0x9A, 0xA6), durationMs);
            AnimateDouble(ThumbTransform, TranslateTransform.XProperty, 0.0, durationMs);
            AnimateDouble(DotHalo, OpacityProperty, 0.0, durationMs);
        }
    }

    private static void AnimateColor(SolidColorBrush brush, Color to, int durationMs)
    {
        if (durationMs <= 0)
        {
            brush.BeginAnimation(SolidColorBrush.ColorProperty, null);
            brush.Color = to;
            return;
        }

        var anim = new ColorAnimation(to, TimeSpan.FromMilliseconds(durationMs))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };
        brush.BeginAnimation(SolidColorBrush.ColorProperty, anim);
    }

    private static void AnimateDouble(DependencyObject target, DependencyProperty prop, double to, int durationMs)
    {
        if (durationMs <= 0)
        {
            if (target is Animatable animatable)
            {
                animatable.BeginAnimation(prop, null);
            }
            target.SetValue(prop, to);
            return;
        }

        var anim = new DoubleAnimation(to, TimeSpan.FromMilliseconds(durationMs))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };
        if (target is UIElement el)
        {
            el.BeginAnimation(prop, anim);
        }
        else if (target is Animatable animatable)
        {
            animatable.BeginAnimation(prop, anim);
        }
    }
}
