using Models;

namespace Analysis;

/// <summary>
/// Aplica um conjunto de métricas (<see cref="MetricSets"/>) à comparação de uma ferramenta.
/// As fórmulas ficam nas próprias métricas; aqui só se calcula as contagens e se percorre a lista.
/// </summary>
public static class MetricsCalculator
{
    public static ToolMetrics Calculate(ComparisonReport comparison, IReadOnlyList<Metric> metrics)
    {
        var counts = new Counts(comparison);

        return new ToolMetrics(
            comparison.Tool,
            metrics.Select(m => new MetricValue(m.Name, m.Compute(counts))).ToList());
    }
}
