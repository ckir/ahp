namespace AHP.Core.Models;

/// <summary>
/// Strongly-typed identifier for an AHP/ANP model.
/// </summary>
/// <param name="Value">The underlying GUID value.</param>
public readonly record struct ModelId(Guid Value)
{
    /// <summary>
    /// Creates a new unique model identifier.
    /// </summary>
    /// <returns>A new <see cref="ModelId"/>.</returns>
    public static ModelId New() => new(Guid.NewGuid());

    /// <summary>
    /// Creates a model identifier from a GUID.
    /// </summary>
    /// <param name="guid">The GUID value.</param>
    /// <returns>A <see cref="ModelId"/> with the specified GUID.</returns>
    public static ModelId From(Guid guid) => new(guid);

    /// <summary>
    /// Creates a model identifier from a string representation.
    /// </summary>
    /// <param name="value">The string representation of a GUID.</param>
    /// <returns>A <see cref="ModelId"/> with the parsed GUID.</returns>
    /// <exception cref="FormatException">Thrown when <paramref name="value"/> is not a valid GUID.</exception>
    public static ModelId Parse(string value) => new(Guid.Parse(value));

    /// <summary>
    /// Tries to parse a model identifier from a string.
    /// </summary>
    /// <param name="value">The string representation of a GUID.</param>
    /// <param name="result">The parsed <see cref="ModelId"/> if successful.</param>
    /// <returns><see langword="true"/> if parsing succeeded; otherwise, <see langword="false"/>.</returns>
    public static bool TryParse(string value, out ModelId result)
    {
        if (Guid.TryParse(value, out var guid))
        {
            result = new ModelId(guid);
            return true;
        }
        result = default;
        return false;
    }

    /// <summary>
    /// Returns the string representation of the underlying GUID.
    /// </summary>
    /// <returns>The GUID as a string.</returns>
    public override string ToString() => Value.ToString();

    /// <summary>
    /// Implicitly converts a <see cref="ModelId"/> to a <see cref="Guid"/>.
    /// </summary>
    /// <param name="id">The model identifier to convert.</param>
    /// <returns>The underlying GUID.</returns>
    public static implicit operator Guid(ModelId id) => id.Value;

    /// <summary>
    /// Implicitly converts a <see cref="Guid"/> to a <see cref="ModelId"/>.
    /// </summary>
    /// <param name="guid">The GUID to convert.</param>
    /// <returns>A <see cref="ModelId"/> with the specified GUID.</returns>
    public static implicit operator ModelId(Guid guid) => new(guid);
}
