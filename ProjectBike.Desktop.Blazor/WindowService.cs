using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace ProjectBike.Desktop.Blazor;

public class WindowService
{
    private const int WmNcLButtonDown = 0x00A1;
    private const int HtCaption = 0x0002;

    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

    private Window? _window;

    public event Action? StateChanged;

    public void Attach(Window window)
    {
        if (_window is not null)
        {
            _window.StateChanged -= OnWindowStateChanged;
        }

        _window = window;
        _window.StateChanged += OnWindowStateChanged;
    }

    public bool IsMaximized => _window?.WindowState == WindowState.Maximized;

    public void Minimize()
    {
        if (_window is not null)
            _window.WindowState = WindowState.Minimized;
    }

    public void ToggleMaximize()
    {
        if (_window is null) return;
        _window.WindowState = _window.WindowState == WindowState.Maximized
            ? WindowState.Normal
            : WindowState.Maximized;
    }

    public void Close() => _window?.Close();

    public void DragMove()
    {
        if (_window is null) return;

        var hwnd = new WindowInteropHelper(_window).Handle;
        if (hwnd == IntPtr.Zero) return;

        ReleaseCapture();
        SendMessage(hwnd, WmNcLButtonDown, new IntPtr(HtCaption), IntPtr.Zero);
    }

    private void OnWindowStateChanged(object? sender, EventArgs e)
    {
        StateChanged?.Invoke();
    }
}


