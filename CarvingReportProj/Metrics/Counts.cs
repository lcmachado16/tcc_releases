using Models;

namespace Analysis;

/// <summary>
/// Contagens de uma comparação, calculadas uma vez e compartilhadas por todas as métricas.
/// Uma métrica que precise de mais do que contagens (tamanhos, hashes) usa <see cref="Results"/>.
/// </summary>
public sealed class Counts
{
    public Counts(ComparisonReport comparison)
    {
        Results = comparison.Results;

        TP = Results.Count(r => r.Detection == Detection.TruePositive);
        FP = Results.Count(r => r.Detection == Detection.FalsePositive);
        FN = Results.Count(r => r.Detection == Detection.FalseNegative);
        IdenticalHash = Results.Count(r => r.Content == ContentMatch.Identical);
        DifferentHash = Results.Count(r => r.Content == ContentMatch.Different);
    }

    public IReadOnlyList<ComparisonResult> Results { get; }

    public int TP { get; }
    public int FP { get; }
    public int FN { get; }

    /// <summary>TP cujo hash bate com o do gabarito.</summary>
    public int IdenticalHash { get; }

    /// <summary>TP cujo hash não bate com o do gabarito.</summary>
    public int DifferentHash { get; }

    /// <summary>TP sem hash de um dos lados (gabarito sem MD5 ou arquivo recuperado não encontrado).</summary>
    public int Unverified => TP - IdenticalHash - DifferentHash;

    /// <summary>
    /// Falso só quando há TP e nenhum deles pôde ser verificado (gabarito sem MD5): aí as
    /// métricas estritas não dizem nada e ficam omitidas em vez de sair como zero.
    /// </summary>
    public bool AnyVerified => TP == 0 || IdenticalHash + DifferentHash > 0;

    /// <summary>TP com a qualidade dada.</summary>
    public int Quality(RecoveryQuality quality) => Results.Count(r => r.Quality == quality);
}
