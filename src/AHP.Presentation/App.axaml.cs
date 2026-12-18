using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using AHP.Presentation.ViewModels;

namespace AHP.Presentation;

/// <summary>
/// Avalonia application class for AHP/ANP Decision Analysis.
/// </summary>
public partial class App : Avalonia.Application
{
    /// <summary>
    /// Gets or sets the service provider for dependency injection.
    /// </summary>
    public IServiceProvider? Services { get; set; }

    /// <summary>
    /// Initializes the application by loading XAML.
    /// </summary>
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    /// <summary>
    /// Called when the application framework initialization is completed.
    /// </summary>
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var mainWindow = new MainWindow();
            
            if (Services != null)
            {
                mainWindow.DataContext = Services.GetRequiredService<MainWindowViewModel>();
                
                // Set the dialog service owner
                var dialogService = Services.GetService<AHP.Presentation.Services.IDialogService>();
                if (dialogService is AHP.Presentation.Services.DialogService ds)
                {
                    ds.SetOwner(mainWindow);
                }
            }
            else
            {
                mainWindow.DataContext = new ViewModels.MainWindowViewModel();
            }

            desktop.MainWindow = mainWindow;
        }

        base.OnFrameworkInitializationCompleted();
    }
}