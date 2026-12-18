using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace AHP.Presentation.Views;

/// <summary>
/// Test view for debugging XAML compilation.
/// </summary>
public partial class TestView : UserControl
{
    public TestView() => InitializeComponent();
    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);
}
