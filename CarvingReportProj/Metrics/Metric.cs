using Models;

namespace Analysis;

/// <summary>
/// Uma métrica: o nome (elemento no XML, coluna no CSV) e a fórmula, declarados juntos.
/// A fórmula devolve nulo quando a métrica não pode ser calculada (divisão por zero, falta de dados).
/// </summary>
public sealed record Metric(string Name, Func<Counts, double?> Compute);

/// <summary>
/// Conjuntos de métricas. Acrescentar uma métrica = uma linha numa lista; usar outro
/// conjunto = passá-lo ao passo CalculateMetrics. A ordem da lista é a ordem de saída.
/// </summary>
public static class MetricSets
{
    /// <summary>Todas as métricas do pipeline.</summary>
    public static readonly IReadOnlyList<Metric> Default = Validated(
    [
        // Contagens
        new("ground_truth_files", c => c.TP + c.FN),
        new("carved_files",       c => c.TP + c.FP),
        new("true_positives",     c => c.TP),
        new("false_positives",    c => c.FP),
        new("false_negatives",    c => c.FN),

        // Detecção
        new("precision", c => Ratio(c.TP, c.TP + c.FP)),
        new("recall",    c => Ratio(c.TP, c.TP + c.FN)),
        new("f1",        c => Ratio(2 * c.TP, 2 * c.TP + c.FP + c.FN)),

        // Qualidade dos TP, pelo tamanho
        new("exact",           c => c.Quality(RecoveryQuality.Exact)),
        new("over_carved",     c => c.Quality(RecoveryQuality.OverCarved)),
        new("truncated",       c => c.Quality(RecoveryQuality.Truncated)),
        new("unknown_quality", c => c.Quality(RecoveryQuality.Unknown)),

        // Conteúdo dos TP, pelo hash
        new("identical",  c => c.IdenticalHash),
        new("different",  c => c.DifferentHash),
        new("unverified", c => c.Unverified),

        // Estritas: só o arquivo byte a byte igual conta como acerto; um TP com conteúdo
        // diferente ou não verificado conta como erro.
        new("strict_precision", c => c.AnyVerified ? Ratio(c.IdenticalHash, c.TP + c.FP) : null),
        new("strict_recall",    c => c.AnyVerified ? Ratio(c.IdenticalHash, c.TP + c.FN) : null),
        new("strict_f1",        c => c.AnyVerified ? Ratio(2 * c.IdenticalHash, 2 * c.IdenticalHash + (c.TP - c.IdenticalHash) + c.FP + c.FN) : null),
    ]);

    /// <summary>Recusa nomes repetidos: viraria coluna duplicada no CSV.</summary>
    public static IReadOnlyList<Metric> Validated(IReadOnlyList<Metric> metrics)
    {
        string? repeated = metrics
            .GroupBy(m => m.Name, StringComparer.Ordinal)
            .FirstOrDefault(g => g.Count() > 1)?.Key;

        return repeated is null
            ? metrics
            : throw new ArgumentException($"Métrica repetida no conjunto: '{repeated}'.", nameof(metrics));
    }

    private static double? Ratio(double numerator, double denominator)
        => denominator == 0 ? null : numerator / denominator;
}
