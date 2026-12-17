using System;
using System.Runtime.InteropServices;
using UnityEngine;

public static class WindowFrame
{
    private const int GWL_STYLE = -16;
    private const long WS_CAPTION = 0x00C00000L;
    private const long WS_SYSMENU = 0x00080000L;
    private const long WS_THICKFRAME = 0x00040000L;
    private const long WS_MINIMIZEBOX = 0x00020000L;
    private const long WS_MAXIMIZEBOX = 0x00010000L;
    private const long WS_POPUP = 0x80000000L;
    private const uint SWP_NOMOVE = 0x0002;
    private const uint SWP_NOZORDER = 0x0004;
    private const uint SWP_FRAMECHANGED = 0x0020;

#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
    [DllImport("user32.dll")]
    private static extern IntPtr GetActiveWindow();

    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
    private static extern IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
    private static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

    [DllImport("user32.dll")]
    private static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);

    [DllImport("user32.dll")]
    private static extern bool AdjustWindowRect(ref RECT lpRect, int dwStyle, bool bMenu);

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);
#endif

    public static void Restore()
    {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        if (Screen.fullScreenMode != FullScreenMode.Windowed)
        {
            return;
        }
        IntPtr window = GetActiveWindow();
        if (window == IntPtr.Zero)
        {
            return;
        }
        long style = GetWindowLongPtr(window, GWL_STYLE).ToInt64();
        if ((style & WS_CAPTION) == WS_CAPTION)
        {
            return;
        }
        GetClientRect(window, out RECT client);
        style = (style & ~WS_POPUP) | WS_CAPTION | WS_SYSMENU | WS_THICKFRAME | WS_MINIMIZEBOX | WS_MAXIMIZEBOX;
        SetWindowLongPtr(window, GWL_STYLE, new IntPtr(style));
        RECT frame = client;
        AdjustWindowRect(ref frame, (int)style, false);
        SetWindowPos(window, IntPtr.Zero, 0, 0, frame.Right - frame.Left, frame.Bottom - frame.Top, SWP_NOMOVE | SWP_NOZORDER | SWP_FRAMECHANGED);
#endif
    }
}
