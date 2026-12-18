using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace AHP.Presentation.Views;

/// <summary>
/// View for the model creation wizard.
/// </summary>
public partial class ModelWizardView : UserControl
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ModelWizardView"/> class.
    /// </summary>
    public ModelWizardView() => InitializeComponent();

    /// <summary>
    /// Initializes the component by loading XAML.
    /// </summary>
    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);
}
