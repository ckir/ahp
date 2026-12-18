namespace AHP.Application.DTOs;

using AHP.Core.Models;
using AHP.Core.ValueObjects;

/// <summary>
/// Data transfer object for a pairwise comparison.
/// </summary>
/// <param name="RowIndex">The row index.</param>
/// <param name="ColumnIndex">The column index.</param>
/// <param name="Value">The comparison value.</param>
public sealed record ComparisonDto(
    int RowIndex,
    int ColumnIndex,
    double Value);

/// <summary>
/// Data transfer object for a pairwise comparison matrix.
/// </summary>
/// <param name="ParentElementId">The parent element identifier.</param>
/// <param name="Size">The matrix size.</param>
/// <param name="Comparisons">The comparisons.</param>
/// <param name="IsComplete">Whether the matrix is complete.</param>
/// <param name="IsReciprocal">Whether the matrix is reciprocal.</param>
public sealed record ComparisonMatrixDto(
    ElementId ParentElementId,
    int Size,
    IReadOnlyList<ComparisonDto> Comparisons,
    bool IsComplete,
    bool IsReciprocal);
