using Writers;

namespace Models;

/// <summary>Gabarito e relatórios das ferramentas sobre uma imagem, já no modelo comum.</summary>
/// <param name="ToolDirectories">
/// Pasta onde está o relatório nativo de cada ferramenta (chave: nome da ferramenta).
/// É a partir dela que os arquivos recuperados são procurados em disco.
/// </param>
public sealed record CarvedReports(
    CarvingReport GroundTruth,
    IReadOnlyList<CarvingReport> ToolReports,
    IReadOnlyDictionary<string, string> ToolDirectories) : IWritable
{
    /// <summary>reports/groundtruth.xml e um reports/&lt;ferramenta&gt;.xml por ferramenta.</summary>
    public IReadOnlyList<string> WriteXml(string outputDirectory)
        => Write(outputDirectory, ".xml", CarvingReportXmlWriter.Write);

    /// <summary>reports/groundtruth.csv e um reports/&lt;ferramenta&gt;.csv por ferramenta.</summary>
    public IReadOnlyList<string> WriteCsv(string outputDirectory)
        => Write(outputDirectory, ".csv", CarvingReportCsvWriter.Write);

    private List<string> Write(string outputDirectory, string extension, Action<CarvingReport, string> write)
    {
        var paths = new List<string>();
        foreach (CarvingReport report in ToolReports.Prepend(GroundTruth))
        {
            string path = OutputLayout.ReportPath(outputDirectory, report.Tool, extension);
            write(report, path);
            paths.Add(path);
        }

        return paths;
    }
}
