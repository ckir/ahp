namespace AHP.Application.Interfaces;

using System.Collections.Generic;
using System.Globalization;

/// <summary>
/// Service interface for localization of static and dynamic content.
/// </summary>
public interface ILocalizationService
{
    /// <summary>
    /// Gets a localized string for the specified key and culture.
    /// </summary>
    /// <param name="key">The localization key.</param>
    /// <param name="culture">The target culture (optional, defaults to current UI culture).</param>
    /// <param name="args">Optional arguments for string formatting.</param>
    /// <returns>The localized string, or the key if not found.</returns>
    string GetString(string key, CultureInfo? culture = null, params object[] args);

    /// <summary>
    /// Gets the list of supported culture names.
    /// </summary>
    /// <returns>A collection of supported culture names.</returns>
    IEnumerable<string> GetSupportedCultures();

    /// <summary>
    /// Checks if a specific culture is supported.
    /// </summary>
    /// <param name="cultureName">The culture name to check.</param>
    /// <returns><see langword="true"/> if the culture is supported; otherwise, <see langword="false"/>.</returns>
    bool IsCultureSupported(string cultureName);
}
