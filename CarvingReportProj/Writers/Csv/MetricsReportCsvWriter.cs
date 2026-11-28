using Models;

namespace Writers;

/// <summary>
/// Grava um <see cref="MetricsReport"/> em CSV, uma linha por ferramenta:
/// <code>
/// image_filename,tool,ground_truth_files,carved_files,true_positives,...,strict_f1
/// L0_Graphic.dd,Scalpel,6,4,4,...,
/// </code>
/// As colunas de métricas são as do conjunto usado, na mesma ordem e com os mesmos nomes
/// dos elementos do XML. Métrica que não pode ser calculada fica vazia.
/// </summary>
public static class MetricsReportCsvWriter
{
    public static void Write(MetricsReport report, string outputPath)
    {
        IReadOnlyList<string> header = ["image_filename", "tool", .. report.MetricNames];

        var rows = report.Tools.Select(m => (IReadOnlyList<string?>)
            [report.ImageFilename, m.Tool, .. ValuesInOrder(m, report.MetricNames)]);

        CsvOutput.Save(outputPath, header, rows);
    }

    // Garante que cada linha segue o cabeçalho, mesmo que uma ferramenta venha com outra ordem.
    private static IEnumerable<string?> ValuesInOrder(ToolMetrics metrics, IReadOnlyList<string> names)
    {
        var byName = metrics.Values.ToDictionary(v => v.Name, v => v.Value, StringComparer.Ordinal);
        if (byName.Count != names.Count || !names.All(byName.ContainsKey))
            throw new InvalidOperationException(
                $"As métricas de {metrics.Tool} não correspondem ao cabeçalho do relatório.");

        return names.Select(name => OutputFormat.Number(byName[name]));
    }
}
