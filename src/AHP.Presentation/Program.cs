using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using AHP.Presentation;

/// <summary>
/// Entry point for the AHP/ANP Decision Analysis application.
/// </summary>
public static class Program
{
    /// <summary>
    /// Initializes and runs the Avalonia application.
    /// </summary>
    /// <param name="args">Command line arguments.</param>
    public static void Main(string[] args)
    {
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    /// <summary>
    /// Builds the Avalonia application.
    /// </summary>
    /// <returns>The configured AppBuilder.</returns>
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace();
}