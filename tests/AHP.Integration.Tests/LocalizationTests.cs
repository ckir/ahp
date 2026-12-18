using AHP.Infrastructure.Localization;
using System.Globalization;
using Xunit;

namespace AHP.Integration.Tests;

/// <summary>
/// Integration tests for localization system.
/// </summary>
public sealed class LocalizationTests : IDisposable
{
    private readonly string _testDirectory;

    public LocalizationTests()
    {
        _testDirectory = Path.Combine(Path.GetTempPath(), "ahp_localization_tests", Guid.NewGuid().ToString());
        Directory.CreateDirectory(_testDirectory);

        // Create test localization files
        CreateTestLocalizationFiles();
    }

    private void CreateTestLocalizationFiles()
    {
        var languages = new[] { "en", "de", "es", "fr", "ja", "zh-Hans" };

        foreach (var lang in languages)
        {
            var langDir = Path.Combine(_testDirectory, lang);
            Directory.CreateDirectory(langDir);

            var content = lang switch
            {
                "en" => """{"AppTitle": "AHP Decision Analysis", "Menu_File_NewModel": "New Model", "Matrix_ConsistencyRatio": "Consistency Ratio: {0:P2}"}""",
                "de" => """{"AppTitle": "AHP Entscheidungsanalyse", "Menu_File_NewModel": "Neues Modell", "Matrix_ConsistencyRatio": "Konsistenzverhältnis: {0:P2}"}""",
                "es" => """{"AppTitle": "Análisis de Decisiones AHP", "Menu_File_NewModel": "Nuevo Modelo", "Matrix_ConsistencyRatio": "Ratio de Consistencia: {0:P2}"}""",
                "fr" => """{"AppTitle": "Analyse de Décision AHP", "Menu_File_NewModel": "Nouveau Modèle", "Matrix_ConsistencyRatio": "Ratio de Cohérence: {0:P2}"}""",
                "ja" => """{"AppTitle": "AHP意思決定分析", "Menu_File_NewModel": "新しいモデル", "Matrix_ConsistencyRatio": "整合比: {0:P2}"}""",
                "zh-Hans" => """{"AppTitle": "AHP决策分析", "Menu_File_NewModel": "新建模型", "Matrix_ConsistencyRatio": "一致性比率: {0:P2}"}""",
                _ => """{}"""
            };

            File.WriteAllText(Path.Combine(langDir, "ui.json"), content);
        }
    }

    [Fact]
    public void JsonLocalizationService_LoadsAllSupportedLanguages()
    {
        // Arrange
        var service = new JsonLocalizationService(_testDirectory);

        // Act
        var cultures = service.GetSupportedCultures().ToList();

        // Assert
        Assert.Contains("en", cultures);
        Assert.Contains("de", cultures);
        Assert.Contains("es", cultures);
        Assert.Contains("fr", cultures);
        Assert.Contains("ja", cultures);
        Assert.Contains("zh-Hans", cultures);
    }

    [Fact]
    public void JsonLocalizationService_ReturnsCorrectTranslation_ForEachLanguage()
    {
        // Arrange
        var service = new JsonLocalizationService(_testDirectory);

        // Act & Assert
        var enTitle = service.GetString("AppTitle", new CultureInfo("en"));
        var deTitle = service.GetString("AppTitle", new CultureInfo("de"));
        var esTitle = service.GetString("AppTitle", new CultureInfo("es"));
        var frTitle = service.GetString("AppTitle", new CultureInfo("fr"));
        var jaTitle = service.GetString("AppTitle", new CultureInfo("ja"));
        var zhTitle = service.GetString("AppTitle", new CultureInfo("zh-Hans"));

        Assert.Equal("AHP Decision Analysis", enTitle);
        Assert.Equal("AHP Entscheidungsanalyse", deTitle);
        Assert.Equal("Análisis de Decisiones AHP", esTitle);
        Assert.Equal("Analyse de Décision AHP", frTitle);
        Assert.Equal("AHP意思決定分析", jaTitle);
        Assert.Equal("AHP决策分析", zhTitle);
    }

    [Fact]
    public void JsonLocalizationService_FallsBackToEnglish_ForMissingKey()
    {
        // Arrange
        var service = new JsonLocalizationService(_testDirectory);

        // Act: Request a key that doesn't exist in any language
        var result = service.GetString("NonExistentKey", new CultureInfo("de"));

        // Assert: Should return the key itself as fallback
        Assert.Equal("NonExistentKey", result);
    }

    [Fact]
    public void JsonLocalizationService_FallsBackToEnglish_ForMissingLanguage()
    {
        // Arrange
        var service = new JsonLocalizationService(_testDirectory);

        // Act: Request a language that doesn't exist
        var result = service.GetString("AppTitle", new CultureInfo("it")); // Italian not in test files

        // Assert: Should fall back to English
        Assert.Equal("AHP Decision Analysis", result);
    }

    [Fact]
    public void JsonLocalizationService_FormatsString_WithArguments()
    {
        // Arrange
        var service = new JsonLocalizationService(_testDirectory);

        // Act
        var result = service.GetString("Matrix_ConsistencyRatio", new CultureInfo("en"), 0.05);

        // Assert - string.Format with P2 adds a space before % in some cultures
        Assert.Contains("5.00", result);
        Assert.Contains("%", result);
    }

    public void Dispose()
    {
        if (Directory.Exists(_testDirectory))
        {
            Directory.Delete(_testDirectory, true);
        }
    }
}
