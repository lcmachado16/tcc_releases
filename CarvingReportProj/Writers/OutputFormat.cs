using System.Globalization;
using Models;

namespace Writers;

/// <summary>
/// Representação textual dos valores, comum ao XML e ao CSV, para que os dois formatos
/// usem os mesmos nomes, códigos e formato de número.
/// </summary>
internal static class OutputFormat
{
    public static string Number(long value) => value.ToString(CultureInfo.InvariantCulture);

    /// <summary>Ponto como separador decimal e precisão completa, qualquer que seja o idioma do sistema.</summary>
    public static string? Number(double? value) => value?.ToString("R", CultureInfo.InvariantCulture);

    public static string Code(Detection detection) => detection switch
    {
        Detection.TruePositive => "TP",
        Detection.FalsePositive => "FP",
        Detection.FalseNegative => "FN",
        _ => throw new ArgumentOutOfRangeException(nameof(detection), detection, null),
    };

    public static string Code(ContentMatch content) => content switch
    {
        ContentMatch.Identical => "identical",
        ContentMatch.Different => "different",
        _ => throw new ArgumentOutOfRangeException(nameof(content), content, null),
    };

    public static string Code(RecoveryQuality quality) => quality switch
    {
        RecoveryQuality.Exact => "exact",
        RecoveryQuality.OverCarved => "over_carved",
        RecoveryQuality.Truncated => "truncated",
        RecoveryQuality.Unknown => "unknown",
        _ => throw new ArgumentOutOfRangeException(nameof(quality), quality, null),
    };
}
