namespace AHP.Infrastructure.Localization;

using AHP.Application.Interfaces;
using Microsoft.Extensions.Localization;
using System.Globalization;

/// <summary>
/// Resource-based localization service using .resx files for static UI strings.
/// </summary>
public sealed class ResourceLocalizationService : ILocalizationService
{
    private readonly IStringLocalizer _localizer;
    private readonly CultureInfo _defaultCulture = new("en");

    /// <summary>
    /// Initializes a new instance of the <see cref="ResourceLocalizationService"/> class.
    /// </summary>
    /// <param name="localizer">The string localizer.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="localizer"/> is null.</exception>
    public ResourceLocalizationService(IStringLocalizer localizer)
    {
        _localizer = localizer ?? throw new ArgumentNullException(nameof(localizer));
    }

    /// <inheritdoc/>
    public string GetString(string key, CultureInfo? culture = null, params object[] args)
    {
        culture ??= _defaultCulture;

        var cultureInfo = culture;
        var originalCulture = CultureInfo.CurrentUICulture;
        
        try
        {
            CultureInfo.CurrentUICulture = cultureInfo;
            var localized = _localizer[key];
            
            if (localized.ResourceNotFound)
            {
                // Fallback to default culture
                CultureInfo.CurrentUICulture = _defaultCulture;
                localized = _localizer[key];
                
                if (localized.ResourceNotFound)
                {
                    return key; // Return key as last resort
                }
            }

            return args.Length > 0 ? string.Format(localized, args) : localized;
        }
        finally
        {
            CultureInfo.CurrentUICulture = originalCulture;
        }
    }

    /// <inheritdoc/>
    public IEnumerable<string> GetSupportedCultures()
    {
        // This would require access to the assembly's resource managers
        // For now, return the default culture
        yield return _defaultCulture.Name;
    }

    /// <inheritdoc/>
    public bool IsCultureSupported(string cultureName)
    {
        try
        {
            var culture = new CultureInfo(cultureName);
            CultureInfo.CurrentUICulture = culture;
            var test = _localizer["TestKey"];
            return !test.ResourceNotFound;
        }
        catch
        {
            return false;
        }
    }
}