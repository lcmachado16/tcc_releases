using Writers;

namespace Models;

/// <summary>Comparação de cada ferramenta com o gabarito de uma imagem, arquivo a arquivo.</summary>
public sealed record Comparisons(
    string ImageFilename,
    IReadOnlyList<ComparisonReport> Reports) : IWritable
{
    /// <summary>Um comparisons/&lt;ferramenta&gt;.xml por ferramenta.</summary>
    public IReadOnlyList<string> WriteXml(string outputDirectory)
        => Write(outputDirectory, ".xml", ComparisonReportXmlWriter.Write);

    /// <summary>Um comparisons/&lt;ferramenta&gt;.csv por ferramenta.</summary>
    public IReadOnlyList<string> WriteCsv(string outputDirectory)
        => Write(outputDirectory, ".csv", ComparisonReportCsvWriter.Write);

    private List<string> Write(string outputDirectory, string extension, Action<ComparisonReport, string> write)
    {
        var paths = new List<string>();
        foreach (ComparisonReport report in Reports)
        {
            string path = OutputLayout.ComparisonPath(outputDirectory, report.Tool, extension);
            write(report, path);
            paths.Add(path);
        }

        return paths;
    }
}
