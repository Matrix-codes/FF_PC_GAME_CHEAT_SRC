using System;
using System.Runtime.InteropServices;

namespace EazXPanel.Helpers;

public static class WindowNativeHelper
{
    public const int WM_HOTKEY = 0x0312;
    public const int HOTKEY_INSERT_ID = 0xE421;
    public const uint MOD_NONE = 0x0000;
    public const uint VK_INSERT = 0x2D;

    private const uint WDA_NONE = 0x00000000;
    private const uint WDA_EXCLUDEFROMCAPTURE = 0x00000011;

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetWindowDisplayAffinity(IntPtr hWnd, uint dwAffinity);

    public static bool SetStreamerMode(IntPtr hWnd, bool enabled)
    {
        if (hWnd == IntPtr.Zero) return false;
        return SetWindowDisplayAffinity(hWnd, enabled ? WDA_EXCLUDEFROMCAPTURE : WDA_NONE);
    }
}
