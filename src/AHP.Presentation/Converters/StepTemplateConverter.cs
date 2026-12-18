using Avalonia.Controls;
using Avalonia.Controls.Templates;
using System;

namespace AHP.Presentation.Converters;

/// <summary>
/// DataTemplate that selects the appropriate template based on the step index.
/// </summary>
public class StepTemplateConverter : IDataTemplate
{
    /// <summary>
    /// Gets or sets the template for step 0 (Model Type).
    /// </summary>
    public IDataTemplate? Step0Template { get; set; }

    /// <summary>
    /// Gets or sets the template for step 1 (Basic Info).
    /// </summary>
    public IDataTemplate? Step1Template { get; set; }

    /// <summary>
    /// Gets or sets the template for step 2 (Structure).
    /// </summary>
    public IDataTemplate? Step2Template { get; set; }

    /// <inheritdoc />
    public Control? Build(object? param)
    {
        if (param is int step)
        {
            return step switch
            {
                0 => Step0Template?.Build(param),
                1 => Step1Template?.Build(param),
                2 => Step2Template?.Build(param),
                _ => null
            };
        }
        return null;
    }

    /// <inheritdoc />
    public bool Match(object? data)
    {
        return data is int;
    }
}
