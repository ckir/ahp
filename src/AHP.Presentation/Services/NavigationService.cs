using System;

namespace AHP.Presentation.Services;

/// <summary>
/// Service for navigating between views in the application.
/// </summary>
public interface INavigationService
{
    /// <summary>
    /// Navigates to the specified view model type.
    /// </summary>
    /// <typeparam name="TViewModel">The type of view model to navigate to.</typeparam>
    /// <param name="parameter">Optional navigation parameter.</param>
    void NavigateTo<TViewModel>(object? parameter = null) where TViewModel : class;

    /// <summary>
    /// Navigates back to the previous view.
    /// </summary>
    void GoBack();

    /// <summary>
    /// Gets a value indicating whether navigation can go back.
    /// </summary>
    bool CanGoBack { get; }

    /// <summary>
    /// Event raised when the current view model changes.
    /// </summary>
    event EventHandler<NavigationEventArgs>? Navigated;
}

/// <summary>
/// Event arguments for navigation events.
/// </summary>
/// <param name="ViewModelType">The type of the new view model.</param>
/// <param name="Parameter">The navigation parameter.</param>
public sealed record NavigationEventArgs(Type ViewModelType, object? Parameter);

/// <summary>
/// Default implementation of INavigationService.
/// </summary>
public sealed class NavigationService : INavigationService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly Stack<Type> _navigationStack = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="NavigationService"/> class.
    /// </summary>
    /// <param name="serviceProvider">The service provider for resolving view models.</param>
    public NavigationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
    }

    /// <inheritdoc />
    public void NavigateTo<TViewModel>(object? parameter = null) where TViewModel : class
    {
        var viewModelType = typeof(TViewModel);
        
        // Push current view model to stack if there is one
        if (_navigationStack.Count > 0)
        {
            // We could track the current view model, but for simplicity we just push the type
        }

        _navigationStack.Push(viewModelType);
        
        var viewModel = _serviceProvider.GetService(viewModelType);
        if (viewModel == null)
        {
            throw new InvalidOperationException($"View model of type {viewModelType.Name} is not registered.");
        }

        Navigated?.Invoke(this, new NavigationEventArgs(viewModelType, parameter));
    }

    /// <inheritdoc />
    public void GoBack()
    {
        if (_navigationStack.Count > 1)
        {
            _navigationStack.Pop(); // Remove current
            var previousType = _navigationStack.Peek(); // Get previous
            
            var viewModel = _serviceProvider.GetService(previousType);
            if (viewModel != null)
            {
                Navigated?.Invoke(this, new NavigationEventArgs(previousType, null));
            }
        }
    }

    /// <inheritdoc />
    public bool CanGoBack => _navigationStack.Count > 1;

    /// <inheritdoc />
    public event EventHandler<NavigationEventArgs>? Navigated;
}