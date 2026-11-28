using Models;

namespace Analysis;

/// <summary>
/// Compara o relatório de uma ferramenta com o gabarito da mesma imagem.
/// </summary>
/// <remarks>
/// Critério de casamento: start_offset. Um arquivo recuperado é verdadeiro positivo quando
/// começa exatamente onde começa um arquivo do gabarito; caso contrário é falso positivo.
/// Arquivos do gabarito sem correspondente são falsos negativos. Se dois arquivos recuperados
/// começam no mesmo offset, só o primeiro casa; os demais contam como falsos positivos.
///
/// Para cada verdadeiro positivo, a qualidade compara os tamanhos e, quando os dois hashes
/// são conhecidos, o conteúdo é verificado pelo MD5.
///
/// Esse critério vale para arquivos contíguos (imagens L0). Para imagens com fragmentação
/// será preciso comparar os trechos (byte runs) de cada arquivo.
/// </remarks>
public static class ReportComparer
{
    public const string MatchingCriterion = "start_offset";

    /// <exception cref="InvalidOperationException">
    /// Os relatórios são de imagens diferentes, ou o gabarito tem dois arquivos no mesmo offset.
    /// </exception>
    public static ComparisonReport Compare(CarvingReport toolReport, CarvingReport groundTruth)
    {
        if (!string.Equals(toolReport.ImageFilename, groundTruth.ImageFilename, StringComparison.OrdinalIgnoreCase))
        {
            
            throw new InvalidOperationException(
                $"O relatório de {toolReport.Tool} é da imagem '{toolReport.ImageFilename}', " +
                $"mas o gabarito é de '{groundTruth.ImageFilename}'.");
        }

        var unmatched = new Dictionary<long, CarvedFile>();
        foreach (CarvedFile original in groundTruth.CarvedFiles)
        {
            if (!unmatched.TryAdd(original.StartOffset, original))
                throw new InvalidOperationException(
                    $"O gabarito tem mais de um arquivo começando no offset {original.StartOffset}.");
        }

        // Comparar cada arquivo recuperado com o gabarito, pelo critério de casamento.
        var results = new List<ComparisonResult>();

        foreach (CarvedFile carved in toolReport.CarvedFiles.OrderBy(f => f.StartOffset))
        {
            if (unmatched.Remove(carved.StartOffset, out CarvedFile? original))
            {
                results.Add(TruePositive(original, carved));
            }
            else
            {
                results.Add(new ComparisonResult(Detection.FalsePositive, null, null, null, carved));
            }
        }


        foreach (CarvedFile original in unmatched.Values)
        {
            results.Add(new ComparisonResult(Detection.FalseNegative, null, null, original, null));
        }

        var ordered = results
            .OrderBy(r => (r.GroundTruth ?? r.Carved)!.StartOffset)
            .ToList();

        return new ComparisonReport(toolReport.Tool, toolReport.ImageFilename, ordered);
    }


    // A qualidade do TP é determinada pelo tamanho do arquivo recuperado em relação ao original.
    private static ComparisonResult TruePositive(CarvedFile original, CarvedFile carved)
    {
        RecoveryQuality quality = (original.Length, carved.Length) switch
        {
            (long originalLength, long carvedLength) when carvedLength == originalLength => RecoveryQuality.Exact,
            (long originalLength, long carvedLength) when carvedLength > originalLength => RecoveryQuality.OverCarved,
            (long, long) => RecoveryQuality.Truncated,
            _ => RecoveryQuality.Unknown,
        };

        ContentMatch? content = (original.Hash, carved.Hash) switch
        {
            (null, _) or (_, null) => null,
            var (a, b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase)
                ? ContentMatch.Identical
                : ContentMatch.Different,
        };

        return new ComparisonResult(Detection.TruePositive, quality, content, original, carved);
    }
}
