# Goat Pannel (`EazXPanel`)

A Windows desktop WPF panel (`net10.0-windows`) featuring a dark crimson UI, 60fps particle backdrop, global hotkey hide/show, screen-capture exclusion, emulator process detection, and a searchable read-only offset reference tab.

> **Note:** This repository contains the WPF UI shell, Win32 window helpers, emulator process checks, and a static read-only offset reference table (`MainWindow.xaml.cs`). It does **not** perform memory reading, writing, or hooking.

## Features

- **Custom Frameless Window** — Rounded `650×470` borderless window with drag-to-move title bar, custom minimize/close animations, and Per-Monitor V2 DPI awareness (`app.manifest`).
- **Animated Crimson Backdrop** — `AmbientBackdrop` renders a radial glow and drifting ember particles synced to `CompositionTarget.Rendering`, paired with a live FPS readout in the footer.
- **Login Gate** — Animated login view with placeholder inputs (`InputHelper`) and spinner transition. Default demo credentials in `MainWindow.xaml.cs` are `2` / `2`.
- **Global Hotkey (`Insert`)** — Registers `VK_INSERT` via Win32 `RegisterHotKey` (`WindowNativeHelper`) to fade and hide/restore the panel from anywhere.
- **Window Controls**
  - **Always on Top** — Syncs `Window.Topmost` across the `Visuals` and `Settings` tabs.
  - **Streamer Mode** — Calls `SetWindowDisplayAffinity` (`WDA_EXCLUDEFROMCAPTURE`) to exclude the window from screen capture.
  - **Guest Reset** — Resets all module toggle cards back to off.
- **Emulator Process Check** — Checks for running processes (`HD-Player`, `Bluestacks`, `BlueStacks`, `MSIAppPlayer`) when module cards are toggled and updates the footer status bar.
- **Searchable Offsets Tab** — Displays 69 read-only field offsets and RVAs across player, Unity, hit part, weapon, aim assist, and mini map categories with live search filtering and one-click clipboard copy.

## Project Structure

```text
├── App.xaml / App.xaml.cs         # WPF application entry point and merged styles
├── EazXPanel.csproj               # .NET 10 Windows WPF project (AssemblyName: Goat-pannel)
├── app.manifest                   # PerMonitorV2 DPI awareness manifest
├── MainWindow.xaml / .cs          # Login view, tabbed module UI, hotkey & status logic
├── Controls/
│   ├── AmbientBackdrop.cs         # 60fps particle and radial glow renderer
│   └── ToggleCard.xaml / .cs      # Animated module toggle card user control
├── Helpers/
│   ├── InputHelper.cs             # Attached properties for placeholders and PasswordBox state
│   └── WindowNativeHelper.cs      # Win32 P/Invoke (RegisterHotKey, SetWindowDisplayAffinity)
└── Themes/
    └── Styles.xaml                # Dark crimson brushes, input, tab, button, and scrollbar styles
```

## Requirements

- Windows 10 / Windows 11
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (with Windows Desktop / WPF workload)

## Build & Run

```powershell
git clone https://github.com/Matrix-codes/FF_PC_GAME_CHEAT_SRC.git
cd FF_PC_GAME_CHEAT_SRC
dotnet build
dotnet run
```

Sign in on the login screen with:

- **Username:** `2`
- **Password:** `2`
