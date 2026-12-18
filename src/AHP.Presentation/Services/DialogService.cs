using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Platform.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AHP.Presentation.Services;

/// <summary>
/// Service for showing dialogs in the Avalonia UI.
/// </summary>
public interface IDialogService
{
    /// <summary>
    /// Shows a message dialog with the specified title and message.
    /// </summary>
    /// <param name="title">The dialog title.</param>
    /// <param name="message">The message to display.</param>
    /// <param name="buttons">The buttons to show (default: OK).</param>
    /// <returns>The button that was clicked.</returns>
    Task<MessageBoxResult> ShowMessageAsync(string title, string message, MessageBoxButtons buttons = MessageBoxButtons.OK);

    /// <summary>
    /// Shows a confirmation dialog.
    /// </summary>
    /// <param name="title">The dialog title.</param>
    /// <param name="message">The confirmation message.</param>
    /// <returns><see langword="true"/> if confirmed; otherwise, <see langword="false"/>.</returns>
    Task<bool> ShowConfirmationAsync(string title, string message);

    /// <summary>
    /// Shows a file open dialog.
    /// </summary>
    /// <param name="title">The dialog title.</param>
    /// <param name="filters">Optional file filters.</param>
    /// <returns>The selected file path, or <see langword="null"/> if cancelled.</returns>
    Task<string?> ShowOpenFileDialogAsync(string title, FileDialogFilter[]? filters = null);

    /// <summary>
    /// Shows a file save dialog.
    /// </summary>
    /// <param name="title">The dialog title.</param>
    /// <param name="defaultFileName">The default file name.</param>
    /// <param name="filters">Optional file filters.</param>
    /// <returns>The selected file path, or <see langword="null"/> if cancelled.</returns>
    Task<string?> ShowSaveFileDialogAsync(string title, string defaultFileName, FileDialogFilter[]? filters = null);
}

/// <summary>
/// Message box button options.
/// </summary>
public enum MessageBoxButtons
{
    /// <summary>OK button only.</summary>
    OK,
    /// <summary>OK and Cancel buttons.</summary>
    OKCancel,
    /// <summary>Yes and No buttons.</summary>
    YesNo,
    /// <summary>Yes, No, and Cancel buttons.</summary>
    YesNoCancel
}

/// <summary>
/// Message box result.
/// </summary>
public enum MessageBoxResult
{
    /// <summary>No button clicked (dialog closed).</summary>
    None,
    /// <summary>OK button clicked.</summary>
    OK,
    /// <summary>Cancel button clicked.</summary>
    Cancel,
    /// <summary>Yes button clicked.</summary>
    Yes,
    /// <summary>No button clicked.</summary>
    No
}

/// <summary>
/// File dialog filter.
/// </summary>
public sealed class FileDialogFilter
{
    /// <summary>
    /// Gets or sets the filter name (e.g., "JSON Files").
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the file extensions (e.g., "json").
    /// </summary>
    public string Extensions { get; set; } = string.Empty;
}

/// <summary>
/// Default implementation of IDialogService using Avalonia dialogs.
/// </summary>
public sealed class DialogService : IDialogService
{
    private Window? _owner;

    /// <summary>
    /// Initializes a new instance of the <see cref="DialogService"/> class.
    /// </summary>
    /// <param name="owner">The owner window for dialogs.</param>
    public DialogService(Window? owner = null)
    {
        _owner = owner;
    }

    /// <summary>
    /// Sets the owner window for dialogs.
    /// </summary>
    /// <param name="owner">The owner window.</param>
    public void SetOwner(Window owner)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
    }

    /// <inheritdoc />
    public async Task<MessageBoxResult> ShowMessageAsync(string title, string message, MessageBoxButtons buttons = MessageBoxButtons.OK)
    {
        var dialog = new Window
        {
            Title = title,
            Width = 400,
            Height = 200,
            WindowStartupLocation = _owner != null ? WindowStartupLocation.CenterOwner : WindowStartupLocation.CenterScreen,
            CanResize = false,
            ShowInTaskbar = false
        };

        var result = MessageBoxResult.None;
        var panel = new StackPanel { Margin = new Avalonia.Thickness(20), Spacing = 15 };
        panel.Children.Add(new TextBlock { Text = message, TextWrapping = Avalonia.Media.TextWrapping.Wrap });

        var buttonPanel = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right, Spacing = 10 };

        Action<MessageBoxResult> closeWithResult = r =>
        {
            result = r;
            dialog.Close();
        };

        switch (buttons)
        {
            case MessageBoxButtons.OK:
                {
                    var btn = new Button { Content = "OK" };
                    btn.Click += (s, e) => closeWithResult(MessageBoxResult.OK);
                    buttonPanel.Children.Add(btn);
                }
                break;
            case MessageBoxButtons.OKCancel:
                {
                    var btnOk = new Button { Content = "OK" };
                    btnOk.Click += (s, e) => closeWithResult(MessageBoxResult.OK);
                    var btnCancel = new Button { Content = "Cancel" };
                    btnCancel.Click += (s, e) => closeWithResult(MessageBoxResult.Cancel);
                    buttonPanel.Children.Add(btnOk);
                    buttonPanel.Children.Add(btnCancel);
                }
                break;
            case MessageBoxButtons.YesNo:
                {
                    var btnYes = new Button { Content = "Yes" };
                    btnYes.Click += (s, e) => closeWithResult(MessageBoxResult.Yes);
                    var btnNo = new Button { Content = "No" };
                    btnNo.Click += (s, e) => closeWithResult(MessageBoxResult.No);
                    buttonPanel.Children.Add(btnYes);
                    buttonPanel.Children.Add(btnNo);
                }
                break;
            case MessageBoxButtons.YesNoCancel:
                {
                    var btnYes = new Button { Content = "Yes" };
                    btnYes.Click += (s, e) => closeWithResult(MessageBoxResult.Yes);
                    var btnNo = new Button { Content = "No" };
                    btnNo.Click += (s, e) => closeWithResult(MessageBoxResult.No);
                    var btnCancel = new Button { Content = "Cancel" };
                    btnCancel.Click += (s, e) => closeWithResult(MessageBoxResult.Cancel);
                    buttonPanel.Children.Add(btnYes);
                    buttonPanel.Children.Add(btnNo);
                    buttonPanel.Children.Add(btnCancel);
                }
                break;
        }

        panel.Children.Add(buttonPanel);
        dialog.Content = panel;

        if (_owner != null)
        {
            await dialog.ShowDialog(_owner);
        }
        else
        {
            // For no owner, just show as a new window
            dialog.Show();
            // Wait for dialog to close
            while (dialog.IsVisible)
            {
                await Task.Delay(50);
            }
        }
        return result;
    }

    /// <inheritdoc />
    public async Task<bool> ShowConfirmationAsync(string title, string message)
    {
        var result = await ShowMessageAsync(title, message, MessageBoxButtons.YesNo);
        return result == MessageBoxResult.Yes;
    }

    /// <inheritdoc />
    public async Task<string?> ShowOpenFileDialogAsync(string title, FileDialogFilter[]? filters = null)
    {
        if (_owner == null) return null;
        
        var storageProvider = _owner.StorageProvider;
        if (storageProvider == null) return null;

        var options = new FilePickerOpenOptions
        {
            Title = title,
            AllowMultiple = false
        };

        if (filters != null && filters.Length > 0)
        {
            options.FileTypeFilter = filters.Select(f => new FilePickerFileType(f.Name)
            {
                Patterns = f.Extensions.Split(',').Select(e => e.Trim().StartsWith("*") ? e.Trim() : "*." + e.Trim()).ToArray()
            }).ToArray();
        }

        var result = await storageProvider.OpenFilePickerAsync(options);
        return result?.Count > 0 ? result[0].Path.LocalPath : null;
    }

    /// <inheritdoc />
    public async Task<string?> ShowSaveFileDialogAsync(string title, string defaultFileName, FileDialogFilter[]? filters = null)
    {
        if (_owner == null) return null;
        
        var storageProvider = _owner.StorageProvider;
        if (storageProvider == null) return null;

        var options = new FilePickerSaveOptions
        {
            Title = title,
            SuggestedFileName = defaultFileName
        };

        if (filters != null && filters.Length > 0)
        {
            options.FileTypeChoices = filters.Select(f => new FilePickerFileType(f.Name)
            {
                Patterns = f.Extensions.Split(',').Select(e => e.Trim().StartsWith("*") ? e.Trim() : "*." + e.Trim()).ToArray()
            }).ToArray();
        }

        var result = await storageProvider.SaveFilePickerAsync(options);
        return result?.Path.LocalPath;
    }
}