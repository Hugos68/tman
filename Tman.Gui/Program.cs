using Avalonia;

namespace Tman.Gui
{
    /// <summary>
    /// Desktop application entry point that starts the Avalonia GUI.
    /// </summary>
    internal static class Program
    {
        public static void Main(string[] args) => BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);

        public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont();
    }
}
