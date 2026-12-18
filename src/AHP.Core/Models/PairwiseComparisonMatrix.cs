namespace AHP.Core.Models;

using AHP.Core.ValueObjects;

/// <summary>
/// Represents a pairwise comparison matrix for AHP/ANP.
/// The matrix is square and reciprocal (a_ij = 1/a_ji).
/// </summary>
public sealed class PairwiseComparisonMatrix
{
    private readonly ComparisonValue[,] _matrix;
    private readonly List<Comparison> _comparisons;

    /// <summary>
    /// Initializes a new instance of the <see cref="PairwiseComparisonMatrix"/> class.
    /// </summary>
    /// <param name="size">The size of the matrix (number of elements being compared).</param>
    /// <param name="comparisons">The pairwise comparisons.</param>
    private PairwiseComparisonMatrix(int size, IEnumerable<Comparison> comparisons)
    {
        Size = size;
        _matrix = new ComparisonValue[size, size];
        _comparisons = comparisons.ToList();

        // Initialize diagonal to 1 (element compared to itself)
        for (int i = 0; i < size; i++)
        {
            _matrix[i, i] = ComparisonValue.FromSaatyScale(1);
        }

        // Fill in the comparisons and their reciprocals
        foreach (var comparison in _comparisons)
        {
            _matrix[comparison.RowIndex, comparison.ColumnIndex] = comparison.Value;
            _matrix[comparison.ColumnIndex, comparison.RowIndex] = comparison.Value.Reciprocal();
        }

        IsReciprocal = ValidateReciprocity();
        IsComplete = ValidateCompleteness();
    }

    /// <summary>
    /// Gets the size of the matrix (number of elements).
    /// </summary>
    public int Size { get; }

    /// <summary>
    /// Gets a value indicating whether the matrix is complete (all pairwise comparisons provided).
    /// </summary>
    public bool IsComplete { get; }

    /// <summary>
    /// Gets a value indicating whether the matrix satisfies reciprocity (a_ij = 1/a_ji).
    /// </summary>
    public bool IsReciprocal { get; }

    /// <summary>
    /// Gets the read-only list of comparisons.
    /// </summary>
    public IReadOnlyList<Comparison> Comparisons => _comparisons.AsReadOnly();

    /// <summary>
    /// Creates a new pairwise comparison matrix.
    /// </summary>
    /// <param name="size">The size of the matrix (must be at least 2).</param>
    /// <param name="comparisons">The pairwise comparisons for the upper triangle (i &lt; j).</param>
    /// <returns>A new <see cref="PairwiseComparisonMatrix"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="size"/> is less than 2.</exception>
    /// <exception cref="ArgumentException">Thrown when comparisons contain invalid indices or duplicates.</exception>
    public static PairwiseComparisonMatrix Create(int size, IEnumerable<Comparison> comparisons)
    {
        if (size < 2)
        {
            throw new ArgumentOutOfRangeException(nameof(size), "Matrix size must be at least 2.");
        }

        var comparisonList = comparisons.ToList();
        ValidateComparisons(size, comparisonList);

        return new PairwiseComparisonMatrix(size, comparisonList);
    }

    /// <summary>
    /// Calculates the principal eigenvalue for this matrix using the power iteration method.
    /// </summary>
    /// <returns>The principal eigenvalue (λ_max).</returns>
    /// <remarks>
    /// This is a simplified calculation for use when the Solver module is not available.
    /// For production use, prefer the Solver module's consistency analyzer.
    /// </remarks>
    public double CalculatePrincipalEigenvalue()
    {
        if (Size < 3)
        {
            return Size; // For 2x2, λ_max = n (perfect consistency)
        }

        var array = ToArray();
        var eigenvector = PowerIteration(array);
        var lambdaMax = ComputeRayleighQuotient(array, eigenvector);
        return lambdaMax;
    }

    private static double[] PowerIteration(double[,] matrix, double tolerance = 1e-10, int maxIterations = 1000)
    {
        int n = matrix.GetLength(0);
        var x = new double[n];
        for (int i = 0; i < n; i++) x[i] = 1.0 / n; // Initial guess: uniform

        for (int iter = 0; iter < maxIterations; iter++)
        {
            var y = new double[n];
            for (int i = 0; i < n; i++)
            {
                double sum = 0;
                for (int j = 0; j < n; j++)
                {
                    sum += matrix[i, j] * x[j];
                }
                y[i] = sum;
            }

            // Normalize
            double norm = 0;
            for (int i = 0; i < n; i++) norm += y[i];
            for (int i = 0; i < n; i++) y[i] /= norm;

            // Check convergence
            double diff = 0;
            for (int i = 0; i < n; i++) diff += Math.Abs(y[i] - x[i]);
            if (diff < tolerance)
            {
                return y;
            }

            Array.Copy(y, x, n);
        }

        return x; // Return best approximation
    }

    private static double ComputeRayleighQuotient(double[,] matrix, double[] vector)
    {
        int n = matrix.GetLength(0);
        var ax = new double[n];
        for (int i = 0; i < n; i++)
        {
            double sum = 0;
            for (int j = 0; j < n; j++)
            {
                sum += matrix[i, j] * vector[j];
            }
            ax[i] = sum;
        }

        double numerator = 0, denominator = 0;
        for (int i = 0; i < n; i++)
        {
            numerator += vector[i] * ax[i];
            denominator += vector[i] * vector[i];
        }

        return denominator > 0 ? numerator / denominator : n;
    }

    /// <summary>
    /// Converts the matrix to a 2D array for numerical computation.
    /// </summary>
    /// <returns>A 2D array of double values.</returns>
    public double[,] ToArray()
    {
        var array = new double[Size, Size];
        for (int i = 0; i < Size; i++)
        {
            for (int j = 0; j < Size; j++)
            {
                array[i, j] = _matrix[i, j].Value;
            }
        }
        return array;
    }

    /// <summary>
    /// Gets the comparison value at the specified position.
    /// </summary>
    /// <param name="row">The row index.</param>
    /// <param name="column">The column index.</param>
    /// <returns>The comparison value.</returns>
    /// <exception cref="IndexOutOfRangeException">Thrown when indices are out of range.</exception>
    public ComparisonValue this[int row, int column] => _matrix[row, column];

    private static void ValidateComparisons(int size, List<Comparison> comparisons)
    {
        var seen = new HashSet<(int, int)>();

        foreach (var c in comparisons)
        {
            if (c.RowIndex >= size || c.ColumnIndex >= size)
            {
                throw new ArgumentException($"Comparison indices must be less than matrix size ({size}).", nameof(comparisons));
            }

            var key = (Math.Min(c.RowIndex, c.ColumnIndex), Math.Max(c.RowIndex, c.ColumnIndex));
            if (!seen.Add(key))
            {
                throw new ArgumentException($"Duplicate comparison for pair ({c.RowIndex}, {c.ColumnIndex}).", nameof(comparisons));
            }
        }
    }

    private bool ValidateReciprocity()
    {
        const double Tolerance = 1e-10;

        for (int i = 0; i < Size; i++)
        {
            for (int j = 0; j < Size; j++)
            {
                if (i != j)
                {
                    var expected = 1.0 / _matrix[i, j].Value;
                    if (Math.Abs(_matrix[j, i].Value - expected) > Tolerance)
                    {
                        return false;
                    }
                }
            }
        }
        return true;
    }

    private bool ValidateCompleteness()
    {
        // A matrix is complete if all upper-triangle positions have comparisons
        var expectedCount = Size * (Size - 1) / 2;
        return _comparisons.Count == expectedCount;
    }
}
