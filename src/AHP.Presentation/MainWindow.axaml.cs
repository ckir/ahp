using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace AHP.Presentation;

/// <summary>
/// Main window for the AHP/ANP Decision Analysis application.
/// </summary>
public partial class MainWindow : Window
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MainWindow"/> class.
    /// </summary>
    public MainWindow() => InitializeComponent();

    /// <summary>
    /// Initializes the component by loading XAML.
    /// </summary>
    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);
}
