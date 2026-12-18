namespace AHP.Infrastructure.Localization;

using AHP.Application.Interfaces;
using System.Globalization;

/// <summary>
/// JSON-based localization service for dynamic content.
/// </summary>
public sealed class JsonLocalizationService : ILocalizationService
{
    private readonly Dictionary<string, Dictionary<string, string>> _catalogs = new();
    private readonly CultureInfo _defaultCulture = new("en");

    /// <summary>
    /// Initializes a new instance of the <see cref="JsonLocalizationService"/> class.
    /// </summary>
    /// <param name="localizationPath">The path to the localization files directory.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="localizationPath"/> is null.</exception>
    /// <exception cref="DirectoryNotFoundException">Thrown when the localization directory does not exist.</exception>
    public JsonLocalizationService(string localizationPath)
    {
        if (string.IsNullOrWhiteSpace(localizationPath))
        {
            throw new ArgumentNullException(nameof(localizationPath));
        }

        if (!Directory.Exists(localizationPath))
        {
            throw new DirectoryNotFoundException($"Localization directory not found: {localizationPath}");
        }

        LoadCatalogs(localizationPath);
    }

    /// <inheritdoc/>
    public string GetString(string key, CultureInfo? culture = null, params object[] args)
    {
        culture ??= _defaultCulture;

        // Try exact culture match
        var cultureName = culture.Name;
        if (_catalogs.TryGetValue(cultureName, out var catalog) && catalog.TryGetValue(key, out var value))
        {
            return args.Length > 0 ? string.Format(value, args) : value;
        }

        // Try parent culture (e.g., "zh-Hans" -> "zh")
        var parentCulture = culture.Parent;
        if (parentCulture != CultureInfo.InvariantCulture && _catalogs.TryGetValue(parentCulture.Name, out catalog) && catalog.TryGetValue(key, out value))
        {
            return args.Length > 0 ? string.Format(value, args) : value;
        }

        // Fallback to default culture
        if (_catalogs.TryGetValue(_defaultCulture.Name, out catalog) && catalog.TryGetValue(key, out value))
        {
            return args.Length > 0 ? string.Format(value, args) : value;
        }

        // Return key as fallback
        return key;
    }

    /// <inheritdoc/>
    public IEnumerable<string> GetSupportedCultures()
    {
        return _catalogs.Keys.OrderBy(k => k);
    }

    /// <inheritdoc/>
    public bool IsCultureSupported(string cultureName)
    {
        return _catalogs.ContainsKey(cultureName);
    }

    /// <summary>
    /// Loads all JSON catalogs from the localization directory.
    /// </summary>
    /// <param name="localizationPath">The path to the localization files.</param>
    private void LoadCatalogs(string localizationPath)
    {
        var jsonFiles = Directory.GetFiles(localizationPath, "*.json", SearchOption.AllDirectories);

        foreach (var file in jsonFiles)
        {
            try
            {
                var fileName = Path.GetFileNameWithoutExtension(file);
                var relativePath = Path.GetRelativePath(localizationPath, file);
                var cultureName = Path.GetDirectoryName(relativePath)?.Replace(Path.DirectorySeparatorChar, '-') ?? fileName;

                // If file is in root, use filename as culture
                if (string.IsNullOrEmpty(Path.GetDirectoryName(relativePath)))
                {
                    cultureName = fileName;
                }

                var json = File.ReadAllText(file);
                var catalog = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(json);

                if (catalog != null)
                {
                    _catalogs[cultureName] = catalog;
                }
            }
            catch
            {
                // Skip invalid files
            }
        }

        // Ensure default culture exists
        if (!_catalogs.ContainsKey(_defaultCulture.Name))
        {
            _catalogs[_defaultCulture.Name] = new Dictionary<string, string>();
        }
    }
}
