namespace AHP.Solver.ANP;

using global::AHP.Core.Models;
using global::AHP.Core.ValueObjects;
using global::AHP.Solver.Interfaces;

/// <summary>
/// Calculates limit priorities for ANP network models using the supermatrix method.
/// </summary>
public sealed class NetworkPriorityCalculator : INetworkPriorityCalculator
{
    private readonly SupermatrixBuilder _supermatrixBuilder = new();
    private readonly SupermatrixConvergence _supermatrixConvergence = new();

    /// <inheritdoc/>
    public IReadOnlyDictionary<ElementId, PriorityVector> CalculateLimitPriorities(NetworkModel model)
    {
        var results = new Dictionary<ElementId, PriorityVector>();

        // Build unweighted supermatrix
        var unweightedSupermatrix = _supermatrixBuilder.BuildUnweightedSupermatrix(model);

        // For simplicity, use equal cluster weights (in full ANP, these come from cluster comparisons)
        int clusterCount = model.ClusterOrder.Count;
        var clusterWeights = new double[clusterCount];
        for (int i = 0; i < clusterCount; i++)
        {
            clusterWeights[i] = 1.0 / clusterCount;
        }

        // Build weighted supermatrix
        var weightedSupermatrix = _supermatrixBuilder.BuildWeightedSupermatrix(unweightedSupermatrix, clusterWeights);

        // Compute limit supermatrix
        var limitSupermatrix = _supermatrixConvergence.ComputeLimitSupermatrix(weightedSupermatrix);

        // Extract limit priorities
        var limitPriorities = _supermatrixConvergence.ExtractLimitPriorities(limitSupermatrix);

        // Map back to clusters
        var allNodes = new List<ElementId>();
        foreach (var clusterId in model.ClusterOrder)
        {
            var cluster = model.GetElement(clusterId) as Cluster;
            if (cluster != null)
            {
                allNodes.AddRange(cluster.NodeIds);
            }
        }

        int nodeIndex = 0;
        foreach (var clusterId in model.ClusterOrder)
        {
            var cluster = model.GetElement(clusterId) as Cluster;
            if (cluster == null) continue;

            int clusterSize = cluster.NodeIds.Count;
            var clusterPriorities = new Weight[clusterSize];

            for (int i = 0; i < clusterSize; i++)
            {
                clusterPriorities[i] = Weight.FromDouble(limitPriorities[nodeIndex++]);
            }

            // Create a consistency ratio (approximate)
            var cr = new ConsistencyRatio(0.0); // ANP doesn't have simple CR

            results[clusterId] = new PriorityVector(clusterPriorities, cr, true);
        }

        return results;
    }
}
