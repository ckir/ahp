namespace AHP.Core.Models;

/// <summary>
/// Strongly-typed identifier for an element (cluster, node, alternative, etc.) in an AHP/ANP model.
/// </summary>
/// <param name="Value">The underlying GUID value.</param>
public readonly record struct ElementId(Guid Value)
{
    /// <summary>
    /// Creates a new unique element identifier.
    /// </summary>
    /// <returns>A new <see cref="ElementId"/>.</returns>
    public static ElementId New() => new(Guid.NewGuid());

    /// <summary>
    /// Creates an element identifier from a GUID.
    /// </summary>
    /// <param name="guid">The GUID value.</param>
    /// <returns>A <see cref="ElementId"/> with the specified GUID.</returns>
    public static ElementId From(Guid guid) => new(guid);

    /// <summary>
    /// Creates an element identifier from a string representation.
    /// </summary>
    /// <param name="value">The string representation of a GUID.</param>
    /// <returns>A <see cref="ElementId"/> with the parsed GUID.</returns>
    /// <exception cref="FormatException">Thrown when <paramref name="value"/> is not a valid GUID.</exception>
    public static ElementId Parse(string value) => new(Guid.Parse(value));

    /// <summary>
    /// Tries to parse an element identifier from a string.
    /// </summary>
    /// <param name="value">The string representation of a GUID.</param>
    /// <param name="result">The parsed <see cref="ElementId"/> if successful.</param>
    /// <returns><see langword="true"/> if parsing succeeded; otherwise, <see langword="false"/>.</returns>
    public static bool TryParse(string value, out ElementId result)
    {
        if (Guid.TryParse(value, out var guid))
        {
            result = new ElementId(guid);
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
    /// Implicitly converts an <see cref="ElementId"/> to a <see cref="Guid"/>.
    /// </summary>
    /// <param name="id">The element identifier to convert.</param>
    /// <returns>The underlying GUID.</returns>
    public static implicit operator Guid(ElementId id) => id.Value;

    /// <summary>
    /// Implicitly converts a <see cref="Guid"/> to an <see cref="ElementId"/>.
    /// </summary>
    /// <param name="guid">The GUID to convert.</param>
    /// <returns>A <see cref="ElementId"/> with the specified GUID.</returns>
    public static implicit operator ElementId(Guid guid) => new(guid);
}
