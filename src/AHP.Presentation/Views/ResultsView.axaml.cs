using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace AHP.Presentation.Views;

/// <summary>
/// View for displaying priority calculation results.
/// </summary>
public partial class ResultsView : UserControl
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ResultsView"/> class.
    /// </summary>
    public ResultsView() => InitializeComponent();

    /// <summary>
    /// Initializes the component by loading XAML.
    /// </summary>
    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);
}
