namespace AHP.Solver.Eigen;

/// <summary>
/// Provides power iteration method for computing the principal eigenvector and eigenvalue of a matrix.
/// </summary>
public static class PowerIteration
{
    /// <summary>
    /// Computes the principal eigenvector and eigenvalue of a square matrix using the power iteration method.
    /// </summary>
    /// <param name="matrix">The square matrix (must be non-negative and irreducible for guaranteed convergence).</param>
    /// <param name="tolerance">The convergence tolerance (default: 1e-10).</param>
    /// <param name="maxIterations">The maximum number of iterations (default: 1000).</param>
    /// <returns>The <see cref="EigenResult"/> containing the eigenvector, eigenvalue, and convergence info.</returns>
    /// <exception cref="ArgumentException">Thrown when the matrix is not square.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when tolerance is not positive or maxIterations is not positive.</exception>
    public static EigenResult Compute(double[,] matrix, double tolerance = 1e-10, int maxIterations = 1000)
    {
        if (matrix.GetLength(0) != matrix.GetLength(1))
        {
            throw new ArgumentException("Matrix must be square.", nameof(matrix));
        }
        if (tolerance <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tolerance), "Tolerance must be positive.");
        }
        if (maxIterations <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxIterations), "Max iterations must be positive.");
        }

        int n = matrix.GetLength(0);

        // Initial guess: uniform distribution
        var x = new double[n];
        for (int i = 0; i < n; i++)
        {
            x[i] = 1.0 / n;
        }

        double eigenvalue = n; // Initial guess

        for (int iter = 0; iter < maxIterations; iter++)
        {
            // y = A * x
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

            // Normalize y to sum = 1 (for stochastic matrices)
            double norm = 0;
            for (int i = 0; i < n; i++)
            {
                norm += y[i];
            }

            if (norm == 0)
            {
                // Matrix has zero column sum, return current approximation
                eigenvalue = ComputeRayleighQuotient(matrix, x);
                return new EigenResult(x, eigenvalue, false, iter);
            }

            for (int i = 0; i < n; i++)
            {
                y[i] /= norm;
            }

            // Compute Rayleigh quotient for eigenvalue estimate
            double newEigenvalue = ComputeRayleighQuotient(matrix, y);

            // Check convergence (change in eigenvector)
            double diff = 0;
            for (int i = 0; i < n; i++)
            {
                diff += Math.Abs(y[i] - x[i]);
            }

            Array.Copy(y, x, n);
            eigenvalue = newEigenvalue;

            if (diff < tolerance)
            {
                return new EigenResult(x, eigenvalue, true, iter + 1);
            }
        }

        return new EigenResult(x, eigenvalue, false, maxIterations);
    }

    /// <summary>
    /// Computes the Rayleigh quotient for eigenvalue estimation.
    /// </summary>
    /// <param name="matrix">The square matrix.</param>
    /// <param name="vector">The vector (eigenvector approximation).</param>
    /// <returns>The Rayleigh quotient (vector^T * A * vector) / (vector^T * vector).</returns>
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
}
