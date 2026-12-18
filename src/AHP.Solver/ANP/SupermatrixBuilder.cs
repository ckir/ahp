namespace AHP.Solver.ANP;

using global::AHP.Core.Models;
using global::AHP.Core.ValueObjects;

/// <summary>
/// Builds the supermatrix for ANP models.
/// </summary>
public sealed class SupermatrixBuilder
{
    /// <summary>
    /// Builds the unweighted supermatrix from a network model.
    /// </summary>
    /// <param name="model">The network model.</param>
    /// <returns>The unweighted supermatrix as a 2D array.</returns>
    public double[,] BuildUnweightedSupermatrix(NetworkModel model)
    {
        // Flatten all nodes from all clusters in order
        var allNodes = new List<ElementId>();
        foreach (var clusterId in model.ClusterOrder)
        {
            var cluster = model.GetElement(clusterId) as Cluster;
            if (cluster != null)
            {
                allNodes.AddRange(cluster.NodeIds);
            }
        }

        int n = allNodes.Count;
        var supermatrix = new double[n, n];

        // Build column-stochastic supermatrix
        // Each column represents the influence of a node on all other nodes
        var nodeToIndex = new Dictionary<ElementId, int>();
        for (int i = 0; i < n; i++)
        {
            nodeToIndex[allNodes[i]] = i;
        }

        // Fill in priorities from comparison matrices
        foreach (var clusterId in model.ClusterOrder)
        {
            var matrix = model.GetComparisonMatrix(clusterId);
            if (matrix == null || !matrix.IsComplete)
            {
                continue;
            }

            var cluster = model.GetElement(clusterId) as Cluster;
            if (cluster == null) continue;

            // For each pair of nodes in this cluster, fill the supermatrix
            var nodeList = cluster.NodeIds.ToList();
            int clusterSize = nodeList.Count;

            for (int i = 0; i < clusterSize; i++)
            {
                for (int j = 0; j < clusterSize; j++)
                {
                    if (i != j && nodeToIndex.TryGetValue(nodeList[i], out int rowIdx) &&
                        nodeToIndex.TryGetValue(nodeList[j], out int colIdx))
                    {
                        supermatrix[rowIdx, colIdx] = matrix[i, j].Value;
                    }
                }
            }
        }

        // Normalize columns to make it column-stochastic
        for (int j = 0; j < n; j++)
        {
            double colSum = 0;
            for (int i = 0; i < n; i++)
            {
                colSum += supermatrix[i, j];
            }

            if (colSum > 0)
            {
                for (int i = 0; i < n; i++)
                {
                    supermatrix[i, j] /= colSum;
                }
            }
        }

        return supermatrix;
    }

    /// <summary>
    /// Builds the weighted supermatrix from the unweighted supermatrix and cluster weights.
    /// </summary>
    /// <param name="unweightedSupermatrix">The unweighted supermatrix.</param>
    /// <param name="clusterWeights">The cluster weights (one per cluster in model order).</param>
    /// <returns>The weighted supermatrix.</returns>
    public double[,] BuildWeightedSupermatrix(double[,] unweightedSupermatrix, double[] clusterWeights)
    {
        int n = unweightedSupermatrix.GetLength(0);
        var weighted = new double[n, n];
        Array.Copy(unweightedSupermatrix, weighted, unweightedSupermatrix.Length);

        // This is a simplified implementation - in full ANP, cluster weights
        // are applied to blocks corresponding to each cluster
        // For now, return the unweighted matrix as-is
        return weighted;
    }
}
