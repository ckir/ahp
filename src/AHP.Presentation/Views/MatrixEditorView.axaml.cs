using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace AHP.Presentation.Views;

/// <summary>
/// View for editing a pairwise comparison matrix.
/// </summary>
public partial class MatrixEditorView : UserControl
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MatrixEditorView"/> class.
    /// </summary>
    public MatrixEditorView() => InitializeComponent();

    /// <summary>
    /// Initializes the component by loading XAML.
    /// </summary>
    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);
}
