namespace AHP.Solver.Eigen;

/// <summary>
/// Represents the result of an eigenvalue computation.
/// </summary>
/// <param name="Eigenvector">The principal eigenvector (normalized to sum = 1).</param>
/// <param name="Eigenvalue">The principal eigenvalue (λ_max).</param>
/// <param name="Converged">Whether the power iteration converged within the specified tolerance.</param>
/// <param name="Iterations">The number of iterations performed.</param>
public readonly record struct EigenResult(
    double[] Eigenvector,
    double Eigenvalue,
    bool Converged,
    int Iterations);
