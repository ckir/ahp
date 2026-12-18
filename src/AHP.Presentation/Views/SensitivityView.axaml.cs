using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace AHP.Presentation.Views;

/// <summary>
/// View for sensitivity analysis.
/// </summary>
public partial class SensitivityView : UserControl
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SensitivityView"/> class.
    /// </summary>
    public SensitivityView() => InitializeComponent();

    /// <summary>
    /// Initializes the component by loading XAML.
    /// </summary>
    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);
}
