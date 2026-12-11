using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using EazXPanel.Controls;
using EazXPanel.Helpers;

namespace EazXPanel;

public partial class MainWindow : Window
{
    private sealed record OffsetEntry(string Category, string Name, string Value);

    private static readonly OffsetEntry[] OffsetEntries =
    {
        new("Player fields", "MainCameraTransform", "0x03F0"),
        new("Player fields", "TeamModeID", "0x043C"),
        new("Player fields", "IsClientBot", "0x04A8"),
        new("Player fields", "Speed", "0x0568"),
        new("Player fields", "ActiveUISightingWeapon", "0x0608"),
        new("Player fields", "AimAssist", "0x0640"),
        new("Player fields", "AimAssistForIceWall", "0x0648"),
        new("Player fields", "AimAssistMode", "0x0668"),
        new("Player methods (RVA)", "Player_IsVisible", "0x0701B26C"),
        new("Player methods (RVA)", "Player_IsVisibleByFlag", "0x0701B2C0"),
        new("Player methods (RVA)", "Player_IsFPPVisible", "0x0701B328"),
        new("Player methods (RVA)", "Player_IsLocalPlayer", "0x06FE2244"),
        new("Player methods (RVA)", "Player_GetTeamIndex", "0x07012980"),
        new("Player methods (RVA)", "Player_GetIsReallyDead", "0x07018C80"),
        new("Player methods (RVA)", "Player_GetHeadBoneTransform", "0x0701A61C"),
        new("Player methods (RVA)", "Player_GetRootTransform", "0x06FFC958"),
        new("Player methods (RVA)", "Player_GetAimAssistOnSighting", "0x0701527C"),
        new("Player methods (RVA)", "Player_GetIsBanAimAssistState", "0x07014EE4"),
        new("Unity (RVA)", "Camera_WorldToScreenPoint", "0x0A0C9750"),
        new("Unity (RVA)", "Transform_GetPosition", "0x0A32F0DC"),
        new("Hit parts (RVA)", "PlayerColliderChecker_GetPartByCollider", "0x050D268C"),
        new("Weapon methods (RVA)", "GetWeaponRecoilProperty", "0x05A26604"),
        new("Weapon methods (RVA)", "GetWeaponAccuracy", "0x05A264DC"),
        new("Weapon methods (RVA)", "GetWeaponDamageNew", "0x05A26134"),
        new("Weapon methods (RVA)", "GetWeaponRateOfFire", "0x05A26208"),
        new("Weapon methods (RVA)", "GetWeaponRange", "0x05A262C8"),
        new("Weapon methods (RVA)", "GetWeaponAmmoClipSize", "0x05A26434"),
        new("Weapon methods (RVA)", "GetWeaponMovementSpeed", "0x05A26818"),
        new("Weapon formulas (RVA)", "AccuracyFormula", "0x05A27564"),
        new("Weapon formulas (RVA)", "RecoilFormula", "0x05A27660"),
        new("Weapon formulas (RVA)", "RateOfFireFormula", "0x05A270B0"),
        new("Aim Assist static fields", "StaticCfg0", "0x0000"),
        new("Aim Assist static fields", "StaticCfg1", "0x0004"),
        new("Aim Assist static fields", "StaticCfg2", "0x0008"),
        new("Aim Assist static fields", "StaticCfg3", "0x000C"),
        new("Aim Assist static fields", "StaticCfg4", "0x0010"),
        new("Aim Assist static fields", "StaticCfg5", "0x0014"),
        new("Aim Assist static fields", "StaticCfg6", "0x0018"),
        new("Aim Assist static fields", "StaticCfg7", "0x001C"),
        new("Aim Assist static fields", "StaticCfg8", "0x0020"),
        new("Aim Assist static fields", "StaticCfg9", "0x0024"),
        new("Aim Assist static fields", "StaticCfg10", "0x0028"),
        new("Aim Assist static fields", "StaticCfg11", "0x002C"),
        new("Aim Assist static fields", "StaticCfg12", "0x003C"),
        new("Aim Assist static fields", "StaticCfg13", "0x004C"),
        new("Aim Assist static fields", "StaticCfg14", "0x005C"),
        new("Aim Assist static fields", "StaticCfg15", "0x006C"),
        new("Aim Assist static fields", "StaticCfg16", "0x0070"),
        new("Aim Assist static fields", "StaticCfg17", "0x0074"),
        new("Aim Assist static fields", "StaticCfg18", "0x0078"),
        new("Aim Assist static fields", "StaticCfg19", "0x007C"),
        new("Aim Assist instance fields", "CurrentTarget", "0x0010"),
        new("Aim Assist instance fields", "LockedTarget", "0x0018"),
        new("Aim Assist instance fields", "TargetList", "0x0020"),
        new("Aim Assist instance fields", "Owner", "0x0030"),
        new("Aim Assist instance fields", "Candidates", "0x0070"),
        new("Aim Assist methods (RVA)", "Update", "0x07C6E3C4"),
        new("Aim Assist methods (RVA)", "HasTarget", "0x07C6FCD4"),
        new("Aim Assist methods (RVA)", "GetTarget", "0x07C6FD24"),
        new("Aim Assist methods (RVA)", "SolveRotation", "0x07C74630"),
        new("Mini Map fields", "MapContainer", "0x0010"),
        new("Mini Map fields", "PointSprite", "0x0018"),
        new("Mini Map fields", "ScanPoints", "0x0020"),
        new("Mini Map fields", "EndTime", "0x0028"),
        new("Mini Map fields", "PointCount", "0x002C"),
        new("Mini Map fields", "ScanData", "0x0038"),
        new("Mini Map methods (RVA)", "OnScan", "0x05BB3BC4"),
        new("Mini Map methods (RVA)", "ShowPoints", "0x05BB4184"),
        new("Mini Map methods (RVA)", "OnScanUpdate", "0x05BB427C"),
    };

    private const string DemoUser = "2";
    private const string DemoPass = "2";

    private readonly Stopwatch _frameClock = Stopwatch.StartNew();
    private double _lastFrameSeconds;
    private int _fpsCounter;
    private double _fpsTimer;

    private Storyboard? _spinnerStoryboard;
    private HwndSource? _hwndSource;
    private IntPtr _hwnd;
    private bool _isSyncingSetting;
    private bool _isHiddenByHotkey;
    private bool _isAuthenticating;
    private int _isBeeping;

    public MainWindow()
    {
        InitializeComponent();
        RefreshOffsetList();
        Loaded += OnWindowLoaded;
        Closed += OnWindowClosed;
    }

    private void OnWindowLoaded(object sender, RoutedEventArgs e)
    {
        _hwnd = new WindowInteropHelper(this).Handle;
        _hwndSource = HwndSource.FromHwnd(_hwnd);
        _hwndSource?.AddHook(WndProc);

        // Global Insert key toggle ("Press Insert to Hide")
        WindowNativeHelper.RegisterHotKey(
            _hwnd,
            WindowNativeHelper.HOTKEY_INSERT_ID,
            WindowNativeHelper.MOD_NONE,
            WindowNativeHelper.VK_INSERT);

        _lastFrameSeconds = _frameClock.Elapsed.TotalSeconds;
        CompositionTarget.Rendering += OnCompositionRendering;

        PlayOpenAnimation();
        UsernameBox.Focus();
    }

    private void OnWindowClosed(object? sender, EventArgs e)
    {
        CompositionTarget.Rendering -= OnCompositionRendering;
        if (_hwnd != IntPtr.Zero)
        {
            WindowNativeHelper.UnregisterHotKey(_hwnd, WindowNativeHelper.HOTKEY_INSERT_ID);
        }
        _hwndSource?.RemoveHook(WndProc);
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WindowNativeHelper.WM_HOTKEY && wParam.ToInt32() == WindowNativeHelper.HOTKEY_INSERT_ID)
        {
            TogglePanelVisibility();
            handled = true;
        }
        return IntPtr.Zero;
    }

    private void TogglePanelVisibility()
    {
        if (_isHiddenByHotkey)
        {
            _isHiddenByHotkey = false;
            Show();
            Activate();
            PlayOpenAnimation();
        }
        else
        {
            _isHiddenByHotkey = true;
            var fadeOut = new DoubleAnimation(0, TimeSpan.FromMilliseconds(130))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
            };
            fadeOut.Completed += (_, _) =>
            {
                if (_isHiddenByHotkey) Hide();
            };
            RootFrame.BeginAnimation(OpacityProperty, fadeOut);
        }
    }

    private void PlayOpenAnimation()
    {
        RootFrame.Opacity = 0;
        WindowScale.ScaleX = 0.965;
        WindowScale.ScaleY = 0.965;

        var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        RootFrame.BeginAnimation(OpacityProperty, new DoubleAnimation(1, TimeSpan.FromMilliseconds(200)) { EasingFunction = ease });
        WindowScale.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(1, TimeSpan.FromMilliseconds(220)) { EasingFunction = ease });
        WindowScale.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(1, TimeSpan.FromMilliseconds(220)) { EasingFunction = ease });
    }

    private void OnCompositionRendering(object? sender, EventArgs e)
    {
        double now = _frameClock.Elapsed.TotalSeconds;
        double dt = Math.Clamp(now - _lastFrameSeconds, 0.0, 0.05);
        _lastFrameSeconds = now;

        Backdrop.Tick(dt);

        _fpsCounter++;
        _fpsTimer += dt;
        if (_fpsTimer >= 0.5)
        {
            int fps = (int)Math.Round(_fpsCounter / _fpsTimer);
            FpsText.Text = $"{fps} fps";
            _fpsCounter = 0;
            _fpsTimer = 0;
        }
    }

    private void OnTitleBarMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }

    private void OnMinimizeClick(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void OnCloseClick(object sender, RoutedEventArgs e)
    {
        var ease = new CubicEase { EasingMode = EasingMode.EaseIn };
        var fade = new DoubleAnimation(0, TimeSpan.FromMilliseconds(120)) { EasingFunction = ease };
        fade.Completed += (_, _) => Close();
        RootFrame.BeginAnimation(OpacityProperty, fade);
    }

    private void OnLoginInputKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            _ = AttemptLoginAsync();
        }
    }

    private void OnLoginClick(object sender, RoutedEventArgs e)
    {
        _ = AttemptLoginAsync();
    }

    private async Task AttemptLoginAsync()
    {
        if (_isAuthenticating) return;

        string user = UsernameBox.Text.Trim();
        string pass = PasswordBox.Password;

        if (user != DemoUser || pass != DemoPass)
        {
            ShowLoginError("Invalid username or password (use 2 / 2).");
            return;
        }

        HideLoginError();
        _isAuthenticating = true;
        LoginButton.IsEnabled = false;
        LoginBtnLabel.Visibility = Visibility.Collapsed;
        ConnectingPanel.Visibility = Visibility.Visible;
        StartSpinner();

        await Task.Delay(1100);

        StopSpinner();
        SessionUserText.Text = user;
        TransitionToMainPanel();
    }

    private void ShowLoginError(string message)
    {
        LoginErrorText.Text = message;
        LoginErrorText.Visibility = Visibility.Visible;
        LoginErrorText.BeginAnimation(OpacityProperty, new DoubleAnimation(1, TimeSpan.FromMilliseconds(150)));
    }

    private void HideLoginError()
    {
        if (LoginErrorText.Visibility == Visibility.Visible)
        {
            LoginErrorText.BeginAnimation(OpacityProperty, null);
            LoginErrorText.Opacity = 0;
            LoginErrorText.Visibility = Visibility.Collapsed;
        }
    }

    private void StartSpinner()
    {
        _spinnerStoryboard = new Storyboard { RepeatBehavior = RepeatBehavior.Forever };
        var anim = new DoubleAnimation(0, 360, TimeSpan.FromMilliseconds(750));
        Storyboard.SetTarget(anim, SpinnerRotate);
        Storyboard.SetTargetProperty(anim, new PropertyPath(RotateTransform.AngleProperty));
        _spinnerStoryboard.Children.Add(anim);
        _spinnerStoryboard.Begin();
    }

    private void StopSpinner()
    {
        _spinnerStoryboard?.Stop();
        _spinnerStoryboard = null;
    }

    private void TransitionToMainPanel()
    {
        var easeOut = new CubicEase { EasingMode = EasingMode.EaseOut };

        var loginFade = new DoubleAnimation(0, TimeSpan.FromMilliseconds(170)) { EasingFunction = easeOut };
        var loginSlide = new DoubleAnimation(-8, TimeSpan.FromMilliseconds(170)) { EasingFunction = easeOut };
        loginFade.Completed += (_, _) =>
        {
            LoginView.Visibility = Visibility.Collapsed;
            MainPanelView.Visibility = Visibility.Visible;
            MainPanelView.Opacity = 0;
            MainSlide.Y = 10;

            MainPanelView.BeginAnimation(OpacityProperty, new DoubleAnimation(1, TimeSpan.FromMilliseconds(220)) { EasingFunction = easeOut });
            MainSlide.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(0, TimeSpan.FromMilliseconds(220)) { EasingFunction = easeOut });
        };

        LoginView.BeginAnimation(OpacityProperty, loginFade);
        LoginSlide.BeginAnimation(TranslateTransform.YProperty, loginSlide);
    }

    private void OnTabChecked(object sender, RoutedEventArgs e)
    {
        if (!IsLoaded || sender is not RadioButton rb) return;

        string title = rb.Content?.ToString() ?? "Aim";
        ActiveTabTitle.Text = title;

        AimTabContent.Visibility = ReferenceEquals(rb, TabAim) ? Visibility.Visible : Visibility.Collapsed;
        BrutalTabContent.Visibility = ReferenceEquals(rb, TabBrutal) ? Visibility.Visible : Visibility.Collapsed;
        VisualsTabContent.Visibility = ReferenceEquals(rb, TabVisuals) ? Visibility.Visible : Visibility.Collapsed;
        SettingsTabContent.Visibility = ReferenceEquals(rb, TabSettings) ? Visibility.Visible : Visibility.Collapsed;
        OffsetsTabContent.Visibility = ReferenceEquals(rb, TabOffsets) ? Visibility.Visible : Visibility.Collapsed;

        TabScrollViewer.ScrollToTop();

        var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        TabBodyContainer.Opacity = 0;
        TabBodySlide.Y = 7;
        TabBodyContainer.BeginAnimation(OpacityProperty, new DoubleAnimation(1, TimeSpan.FromMilliseconds(180)) { EasingFunction = ease });
        TabBodySlide.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(0, TimeSpan.FromMilliseconds(180)) { EasingFunction = ease });
    }

    private void OnOffsetSearchChanged(object sender, TextChangedEventArgs e) => RefreshOffsetList();

    private void RefreshOffsetList()
    {
        if (OffsetsItemsControl is null) return;
        string query = OffsetSearchBox?.Text?.Trim() ?? string.Empty;
        OffsetsItemsControl.ItemsSource = string.IsNullOrEmpty(query)
            ? OffsetEntries
            : OffsetEntries.Where(x => x.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
                || x.Category.Contains(query, StringComparison.OrdinalIgnoreCase)
                || x.Value.Contains(query, StringComparison.OrdinalIgnoreCase)).ToArray();
    }

    private void OnCopyOffsetClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string value })
        {
            try
            {
                Clipboard.SetText(value);
                SetStatus($"Copied {value}", "#2ECC71");
            }
            catch (Exception)
            {
                SetStatus("Could not copy offset", "#D4222A");
            }
        }
    }

    private static readonly string[] EmulatorProcessNames =
    {
        "HD-Player",
        "Bluestacks",
        "BlueStacks",
        "MSIAppPlayer"
    };

    private static bool IsEmulatorRunning()
    {
        foreach (string name in EmulatorProcessNames)
        {
            Process[] procs = Process.GetProcessesByName(name);
            bool found = procs.Length > 0;
            foreach (Process p in procs)
            {
                p.Dispose();
            }
            if (found) return true;
        }
        return false;
    }

    private void PlayToggleBeep(bool isOn)
    {
        if (!isOn) return;
        if (Interlocked.CompareExchange(ref _isBeeping, 1, 0) != 0) return;

        _ = Task.Run(() =>
        {
            try
            {
                Console.Beep(900, 65);
            }
            catch
            {
                System.Media.SystemSounds.Beep.Play();
            }
            finally
            {
                Volatile.Write(ref _isBeeping, 0);
            }
        });
    }

    private void OnModuleToggled(object? sender, bool isOn)
    {
        if (sender is not ToggleCard card) return;
        PlayToggleBeep(isOn);

        if (!IsEmulatorRunning())
        {
            if (isOn || AnyModuleEnabled())
            {
                SetStatus("Emulator not found!", "#D4222A");
            }
            else
            {
                SetStatus("Waiting...", "#D4222A");
            }
            return;
        }

        SetStatus($"{card.Title} {(isOn ? "enabled" : "disabled")}", isOn ? "#2ECC71" : "#D4222A");
    }

    private bool AnyModuleEnabled()
    {
        foreach (UIElement child in AimTabContent.Children)
            if (child is ToggleCard c && c.IsChecked) return true;
        foreach (UIElement child in BrutalTabContent.Children)
            if (child is ToggleCard c && c.IsChecked) return true;
        foreach (UIElement child in VisualsTabContent.Children)
            if (child is ToggleCard c && !ReferenceEquals(c, VisualsAlwaysOnTopCard) && !ReferenceEquals(c, VisualsStreamerModeCard) && c.IsChecked)
                return true;
        return false;
    }

    private void OnAlwaysOnTopToggled(object? sender, bool isOn)
    {
        if (_isSyncingSetting) return;
        _isSyncingSetting = true;
        try
        {
            PlayToggleBeep(isOn);
            Topmost = isOn;
            VisualsAlwaysOnTopCard.IsChecked = isOn;
            SettingsAlwaysOnTopCard.IsChecked = isOn;
            SetStatus($"Always on top {(isOn ? "enabled" : "disabled")}", isOn ? "#2ECC71" : "#D4222A");
        }
        finally
        {
            _isSyncingSetting = false;
        }
    }

    private void OnStreamerModeToggled(object? sender, bool isOn)
    {
        if (_isSyncingSetting) return;
        _isSyncingSetting = true;
        try
        {
            PlayToggleBeep(isOn);
            bool ok = WindowNativeHelper.SetStreamerMode(_hwnd, isOn);
            VisualsStreamerModeCard.IsChecked = isOn;
            SettingsStreamerModeCard.IsChecked = isOn;
            SetStatus(
                ok ? $"Streamer Mode {(isOn ? "enabled" : "disabled")}" : "Streamer Mode unavailable",
                ok && isOn ? "#2ECC71" : "#D4222A");
        }
        finally
        {
            _isSyncingSetting = false;
        }
    }

    private async void OnGuestResetToggled(object? sender, bool isOn)
    {
        if (!isOn) return;
        PlayToggleBeep(true);

        foreach (UIElement child in AimTabContent.Children)
            if (child is ToggleCard c) c.IsChecked = false;
        foreach (UIElement child in BrutalTabContent.Children)
            if (child is ToggleCard c) c.IsChecked = false;
        foreach (UIElement child in VisualsTabContent.Children)
            if (child is ToggleCard c && !ReferenceEquals(c, VisualsAlwaysOnTopCard) && !ReferenceEquals(c, VisualsStreamerModeCard))
                c.IsChecked = false;

        SetStatus("Modules reset to default", "#E5A024");
        await Task.Delay(350);
        GuestResetCard.IsChecked = false;
    }

    private void SetStatus(string text, string dotHex)
    {
        StatusText.Text = text;
        StatusText.BeginAnimation(OpacityProperty, new DoubleAnimation(0.4, 1.0, TimeSpan.FromMilliseconds(160)));
        if (ColorConverter.ConvertFromString(dotHex) is Color c)
        {
            FooterDot.Fill = new SolidColorBrush(c);
        }
    }
}
