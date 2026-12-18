using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AHP.Core.Models;
using AHP.Core.ValueObjects;
using AHP.Solver.AHP;
using AHP.Solver.Interfaces;
using Avalonia.Media;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace AHP.Presentation.ViewModels;

/// <summary>
/// Represents a single cell in the matrix grid.
/// </summary>
public sealed class MatrixCell : INotifyPropertyChanged
{
    private ComparisonValue _value;
    private bool _isDiagonal;
    private bool _isUpperTriangle;

    public int Row { get; }
    public int Column { get; }
    public string RowLabel { get; }

    public ComparisonValue Value
    {
        get => _value;
        set
        {
            if (!_value.Equals(value))
            {
                _value = value;
                OnPropertyChanged(nameof(Value));
                OnPropertyChanged(nameof(DisplayValue));
            }
        }
    }

    public string DisplayValue => _value.ToString();

    public bool IsDiagonal
    {
        get => _isDiagonal;
        set
        {
            _isDiagonal = value;
            OnPropertyChanged(nameof(BackgroundBrush));
            OnPropertyChanged(nameof(FontWeight));
        }
    }

    public bool IsUpperTriangle
    {
        get => _isUpperTriangle;
        set
        {
            _isUpperTriangle = value;
            OnPropertyChanged(nameof(BackgroundBrush));
        }
    }

    public IBrush BackgroundBrush
    {
        get
        {
            if (IsDiagonal) return new SolidColorBrush(Color.Parse("#E0E0E0"));
            if (IsUpperTriangle) return Brushes.White;
            return new SolidColorBrush(Color.Parse("#F5F5F5"));
        }
    }

    public FontWeight FontWeight => IsDiagonal ? FontWeight.Bold : FontWeight.Normal;

    public MatrixCell(int row, int column, string rowLabel, ComparisonValue value)
    {
        Row = row;
        Column = column;
        RowLabel = rowLabel;
        _value = value;
        _isDiagonal = row == column;
        _isUpperTriangle = row < column;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

/// <summary>
/// Represents a row in the matrix grid.
/// </summary>
public sealed class MatrixRow
{
    public string RowLabel { get; }
    public ObservableCollection<MatrixCell> Cells { get; } = new();

    public MatrixRow(string rowLabel)
    {
        RowLabel = rowLabel;
    }
}

/// <summary>
/// View model for editing a pairwise comparison matrix.
/// </summary>
public sealed partial class MatrixEditorViewModel : ObservableObject
{
    private readonly IPriorityCalculator _priorityCalculator;
    private readonly ConsistencyAnalyzer _consistencyAnalyzer;
    private readonly ComparisonValue[,] _matrixValues;
    private readonly int _size;
    private readonly string[] _elementNames;
    private ConsistencyRatio? _consistencyRatio;
    private ObservableCollection<MatrixRow> _matrixRows = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="MatrixEditorViewModel"/> class.
    /// </summary>
    /// <param name="priorityCalculator">The priority calculator for computing weights.</param>
    /// <param name="size">The size of the matrix (number of elements to compare).</param>
    /// <param name="elementNames">Optional names for the elements being compared.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="size"/> is less than 2.</exception>
    public MatrixEditorViewModel(IPriorityCalculator priorityCalculator, int size, string[]? elementNames = null)
    {
        if (size < 2)
        {
            throw new ArgumentOutOfRangeException(nameof(size), "Matrix size must be at least 2.");
        }

        _priorityCalculator = priorityCalculator ?? throw new ArgumentNullException(nameof(priorityCalculator));
        _consistencyAnalyzer = new ConsistencyAnalyzer();
        _size = size;
        _matrixValues = new ComparisonValue[size, size];
        _elementNames = elementNames ?? Enumerable.Range(0, size).Select(i => $"Element {i + 1}").ToArray();

        // Initialize diagonal to 1 (element compared to itself)
        for (int i = 0; i < size; i++)
        {
            _matrixValues[i, i] = ComparisonValue.FromSaatyScale(1);
        }

        // Initialize off-diagonal to 1 (equal importance)
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                if (i != j)
                {
                    _matrixValues[i, j] = ComparisonValue.FromSaatyScale(1);
                }
            }
        }

        BuildMatrixRows();
    }

    /// <summary>
    /// Gets the size of the matrix.
    /// </summary>
    public int Size => _size;

    /// <summary>
    /// Gets the matrix values as a 2D array.
    /// </summary>
    public ComparisonValue[,] Matrix => _matrixValues;

    /// <summary>
    /// Gets the matrix rows for display in a DataGrid.
    /// </summary>
    public ObservableCollection<MatrixRow> MatrixRows => _matrixRows;

    /// <summary>
    /// Gets the consistency ratio for the current matrix.
    /// </summary>
    public ConsistencyRatio? ConsistencyRatio => _consistencyRatio;

    /// <summary>
    /// Gets the consistency index.
    /// </summary>
    public double ConsistencyIndex
    {
        get
        {
            if (_consistencyRatio is not { Value: var cr } || cr <= 0) return 0;
            var ri = AHP.Core.Models.ConsistencyRatio.GetRandomIndex(_size);
            return ri > 0 ? cr * ri : 0;
        }
    }

    /// <summary>
    /// Gets the random index for the current matrix size.
    /// </summary>
    public double RandomIndex => AHP.Core.Models.ConsistencyRatio.GetRandomIndex(_size);

    /// <summary>
    /// Gets the consistency status text.
    /// </summary>
    public string ConsistencyStatus
    {
        get
        {
            if (_consistencyRatio == null) return "Incomplete";
            if (_consistencyRatio.Value.IsAcceptable) return "Acceptable";
            if (_consistencyRatio.Value.IsHigh) return "High Inconsistency";
            return "Warning";
        }
    }

    /// <summary>
    /// Gets whether the matrix is complete (all comparisons filled).
    /// </summary>
    public bool IsComplete
    {
        get
        {
            var matrix = ToPairwiseComparisonMatrix();
            return matrix.IsComplete;
        }
    }

    /// <summary>
    /// Gets the number of completed comparisons.
    /// </summary>
    public int CompletedComparisons
    {
        get
        {
            var matrix = ToPairwiseComparisonMatrix();
            return matrix.Comparisons.Count;
        }
    }

    /// <summary>
    /// Gets the total number of required comparisons.
    /// </summary>
    public int TotalComparisons => _size * (_size - 1) / 2;

    /// <summary>
    /// Gets the column headers for the matrix.
    /// </summary>
    public string[] ColumnHeaders => _elementNames;

    /// <summary>
    /// Gets or sets the parent element name for display.
    /// </summary>
    public string ParentElementName { get; set; } = "Elements";

    /// <summary>
    /// Sets a comparison value at the specified position and automatically sets the reciprocal.
    /// </summary>
    /// <param name="row">The row index (0-based).</param>
    /// <param name="column">The column index (0-based).</param>
    /// <param name="value">The comparison value.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when indices are out of range.</exception>
    public void SetComparison(int row, int column, ComparisonValue value)
    {
        if (row < 0 || row >= _size || column < 0 || column >= _size)
        {
            throw new ArgumentOutOfRangeException($"Indices ({row}, {column}) are out of range for matrix of size {_size}.");
        }

        if (row == column)
        {
            return; // Diagonal is always 1
        }

        _matrixValues[row, column] = value;
        _matrixValues[column, row] = value.Reciprocal();

        // Update the UI cells
        UpdateCell(row, column, value);
        UpdateCell(column, row, value.Reciprocal());

        RecalculateConsistency();
    }

    /// <summary>
    /// Gets the comparison value at the specified position.
    /// </summary>
    /// <param name="row">The row index.</param>
    /// <param name="column">The column index.</param>
    /// <returns>The comparison value.</returns>
    public ComparisonValue GetComparison(int row, int column) => _matrixValues[row, column];

    /// <summary>
    /// Gets the column header for the specified index.
    /// </summary>
    /// <param name="column">The column index.</param>
    /// <returns>The column header text.</returns>
    public string GetColumnHeader(int column) => _elementNames[column];

    /// <summary>
    /// Creates a PairwiseComparisonMatrix from the current matrix values.
    /// </summary>
    /// <returns>A new <see cref="PairwiseComparisonMatrix"/> containing all comparisons.</returns>
    public PairwiseComparisonMatrix ToPairwiseComparisonMatrix()
    {
        var comparisons = new List<Comparison>();

        for (int i = 0; i < _size; i++)
        {
            for (int j = i + 1; j < _size; j++)
            {
                comparisons.Add(new Comparison(i, j, _matrixValues[i, j]));
            }
        }

        return PairwiseComparisonMatrix.Create(_size, comparisons);
    }

    /// <summary>
    /// Command to auto-fill reciprocal values.
    /// </summary>
    [RelayCommand]
    private void AutoFill()
    {
        // Reciprocals are already auto-filled in SetComparison
        // This could be extended to fill unset values based on transitivity
        RecalculateConsistency();
    }

    /// <summary>
    /// Command to clear all comparisons (reset to 1).
    /// </summary>
    [RelayCommand]
    private void Clear()
    {
        for (int i = 0; i < _size; i++)
        {
            for (int j = 0; j < _size; j++)
            {
                if (i != j)
                {
                    _matrixValues[i, j] = ComparisonValue.FromSaatyScale(1);
                    UpdateCell(i, j, ComparisonValue.FromSaatyScale(1));
                }
            }
        }

        RecalculateConsistency();
    }

    /// <summary>
    /// Command to save the comparisons.
    /// </summary>
    [RelayCommand]
    private void Save()
    {
        // In a real application, this would save to the model
        // For now, just recalculate consistency
        RecalculateConsistency();
    }

    private void BuildMatrixRows()
    {
        _matrixRows.Clear();

        for (int row = 0; row < _size; row++)
        {
            var matrixRow = new MatrixRow(_elementNames[row]);

            for (int col = 0; col < _size; col++)
            {
                var cell = new MatrixCell(row, col, _elementNames[row], _matrixValues[row, col]);
                matrixRow.Cells.Add(cell);
            }

            _matrixRows.Add(matrixRow);
        }
    }

    private void UpdateCell(int row, int column, ComparisonValue value)
    {
        if (row >= 0 && row < _matrixRows.Count && column < _matrixRows[row].Cells.Count)
        {
            _matrixRows[row].Cells[column].Value = value;
        }
    }

    private void RecalculateConsistency()
    {
        var matrix = ToPairwiseComparisonMatrix();

        // Only calculate CR if matrix is complete
        if (matrix.IsComplete)
        {
            _consistencyRatio = _consistencyAnalyzer.Analyze(matrix);
        }
        else
        {
            _consistencyRatio = null;
        }

        OnPropertyChanged(nameof(ConsistencyRatio));
        OnPropertyChanged(nameof(ConsistencyIndex));
        OnPropertyChanged(nameof(RandomIndex));
        OnPropertyChanged(nameof(ConsistencyStatus));
        OnPropertyChanged(nameof(IsComplete));
        OnPropertyChanged(nameof(CompletedComparisons));
    }
}
