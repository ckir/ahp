namespace AHP.Core.Models;

using AHP.Core.ValueObjects;

/// <summary>
/// Represents a single pairwise comparison between two elements.
/// </summary>
public sealed class Comparison
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Comparison"/> class.
    /// </summary>
    /// <param name="rowIndex">The row index (must be non-negative).</param>
    /// <param name="columnIndex">The column index (must be non-negative).</param>
    /// <param name="value">The comparison value.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when indices are negative or equal.</exception>
    /// <exception cref="ArgumentException">Thrown when row and column indices are equal.</exception>
    public Comparison(int rowIndex, int columnIndex, ComparisonValue value)
    {
        if (rowIndex < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(rowIndex), "Row index must be non-negative.");
        }
        if (columnIndex < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(columnIndex), "Column index must be non-negative.");
        }
        if (rowIndex == columnIndex)
        {
            throw new ArgumentException("Row and column indices must be different for a comparison.", nameof(columnIndex));
        }
        if (value.Value <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Comparison value must be positive.");
        }

        RowIndex = rowIndex;
        ColumnIndex = columnIndex;
        Value = value;
    }

    /// <summary>
    /// Gets the row index (first element).
    /// </summary>
    public int RowIndex { get; }

    /// <summary>
    /// Gets the column index (second element).
    /// </summary>
    public int ColumnIndex { get; }

    /// <summary>
    /// Gets the comparison value indicating relative importance of row over column.
    /// </summary>
    public ComparisonValue Value { get; }

    /// <summary>
    /// Gets the reverse comparison (swapped row/column with reciprocal value).
    /// </summary>
    /// <returns>A new <see cref="Comparison"/> representing the reverse comparison.</returns>
    public Comparison Reverse() => new(ColumnIndex, RowIndex, Value.Reciprocal());

    /// <summary>
    /// Checks if this comparison involves the specified index.
    /// </summary>
    /// <param name="index">The index to check.</param>
    /// <returns><see langword="true"/> if the comparison involves the index; otherwise, <see langword="false"/>.</returns>
    public bool Involves(int index) => RowIndex == index || ColumnIndex == index;

    /// <summary>
    /// Returns a string representation of the comparison.
    /// </summary>
    /// <returns>A string in the format "RowIndex,ColumnIndex: Value".</returns>
    public override string ToString() => $"{RowIndex},{ColumnIndex}: {Value}";
}
