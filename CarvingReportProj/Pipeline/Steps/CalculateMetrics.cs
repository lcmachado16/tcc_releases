using Analysis;
using Models;

namespace Pipeline.Steps;

/// <summary>
/// Agrega as comparações em métricas por ferramenta.
/// Sem argumento usa <see cref="MetricSets.Default"/>; para outras métricas, passe outro conjunto:
/// <c>new CalculateMetrics(meuConjunto)</c>.
/// </summary>
public sealed class CalculateMetrics(IReadOnlyList<Metric> metrics) : IStep<Comparisons, MetricsReport>
{
    private readonly IReadOnlyList<Metric> _metrics = MetricSets.Validated(metrics);

    public CalculateMetrics() : this(MetricSets.Default) { }

    public MetricsReport Run(Comparisons input, PipelineContext context)
        => new(
            input.ImageFilename,
            _metrics.Select(m => m.Name).ToList(),
            input.Reports.Select(report => MetricsCalculator.Calculate(report, _metrics)).ToList());
}
