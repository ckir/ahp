namespace AHP.Solver.ANP;

using global::AHP.Solver.Eigen;

/// <summary>
/// Computes the limit supermatrix for ANP models by raising to powers until convergence.
/// </summary>
public sealed class SupermatrixConvergence
{
    /// <summary>
    /// Computes the limit supermatrix by repeated squaring until convergence.
    /// </summary>
    /// <param name="weightedSupermatrix">The weighted supermatrix (column-stochastic).</param>
    /// <param name="tolerance">The convergence tolerance (default: 1e-10).</param>
    /// <param name="maxIterations">The maximum number of squaring operations (default: 50).</param>
    /// <returns>The limit supermatrix.</returns>
    /// <remarks>
    /// For a column-stochastic matrix, the limit is found by computing W^(2^k)
    /// until consecutive powers are equal within tolerance.
    /// </remarks>
    public double[,] ComputeLimitSupermatrix(double[,] weightedSupermatrix, double tolerance = 1e-10, int maxIterations = 50)
    {
        int n = weightedSupermatrix.GetLength(0);
        var current = (double[,])weightedSupermatrix.Clone();

        for (int iter = 0; iter < maxIterations; iter++)
        {
            var next = MatrixMultiply(current, current);

            // Check convergence
            double maxDiff = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    maxDiff = Math.Max(maxDiff, Math.Abs(next[i, j] - current[i, j]));
                }
            }

            current = next;

            if (maxDiff < tolerance)
            {
                return current;
            }
        }

        return current; // Return best approximation
    }

    /// <summary>
    /// Extracts the limit priorities from the limit supermatrix.
    /// </summary>
    /// <param name="limitSupermatrix">The limit supermatrix.</param>
    /// <returns>The limit priority vector (any column of the limit matrix).</returns>
    /// <remarks>
    /// In a converged supermatrix, all columns are identical and represent the limit priorities.
    /// </remarks>
    public double[] ExtractLimitPriorities(double[,] limitSupermatrix)
    {
        int n = limitSupermatrix.GetLength(0);
        var priorities = new double[n];

        // Take the first column (all columns should be identical in the limit)
        for (int i = 0; i < n; i++)
        {
            priorities[i] = limitSupermatrix[i, 0];
        }

        // Normalize to sum = 1
        double sum = 0;
        for (int i = 0; i < n; i++) sum += priorities[i];
        if (sum > 0)
        {
            for (int i = 0; i < n; i++) priorities[i] /= sum;
        }

        return priorities;
    }

    private static double[,] MatrixMultiply(double[,] a, double[,] b)
    {
        int n = a.GetLength(0);
        var result = new double[n, n];

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                double sum = 0;
                for (int k = 0; k < n; k++)
                {
                    sum += a[i, k] * b[k, j];
                }
                result[i, j] = sum;
            }
        }

        return result;
    }
}
