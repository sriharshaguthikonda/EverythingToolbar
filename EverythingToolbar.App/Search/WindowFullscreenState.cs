using System.Windows;

namespace EverythingToolbar.App.Search
{
    /// <summary>Everything the fullscreen toggle needs to remember about the normal window chrome.</summary>
    public sealed record WindowChromeSnapshot(WindowStyle Style, ResizeMode Resize, WindowState State);

    /// <summary>
    /// Pure fullscreen (UI-009) decision logic: fullscreen means chromeless + maximized. Entering
    /// takes a snapshot; leaving restores it. Keeps the toggle unit-testable without a real window.
    /// </summary>
    public static class WindowFullscreenLogic
    {
        public static bool IsFullscreen(WindowStyle style, WindowState state)
        {
            return style == WindowStyle.None && state == WindowState.Maximized;
        }
    }
}
