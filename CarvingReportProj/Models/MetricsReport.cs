using Writers;

namespace Models;

/// <summary>O valor de uma métrica. Nulo quando ela não pode ser calculada.</summary>
public sealed record MetricValue(string Name, double? Value);

/// <summary>
/// Métricas de uma ferramenta sobre uma imagem, na ordem do conjunto usado.
/// Os nomes e as fórmulas estão em Analysis.MetricSets.
/// </summary>
public sealed record ToolMetrics(string Tool, IReadOnlyList<MetricValue> Values);

/// <summary>Métricas de todas as ferramentas sobre uma mesma imagem.</summary>
/// <param name="MetricNames">
/// Nomes das métricas, na ordem de saída. Iguais para todas as ferramentas: é o cabeçalho do CSV.
/// </param>
public sealed record MetricsReport(
    string ImageFilename,
    IReadOnlyList<string> MetricNames,
    IReadOnlyList<ToolMetrics> Tools) : IWritable
{
    /// <summary>metrics.xml.</summary>
    public IReadOnlyList<string> WriteXml(string outputDirectory)
    {
        string path = OutputLayout.MetricsPath(outputDirectory, ".xml");
        MetricsReportXmlWriter.Write(this, path);
        return [path];
    }

    /// <summary>metrics.csv, uma linha por ferramenta.</summary>
    public IReadOnlyList<string> WriteCsv(string outputDirectory)
    {
        string path = OutputLayout.MetricsPath(outputDirectory, ".csv");
        MetricsReportCsvWriter.Write(this, path);
        return [path];
    }
}
