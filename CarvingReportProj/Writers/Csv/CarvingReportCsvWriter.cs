using Models;

namespace Writers;

/// <summary>
/// Grava um <see cref="CarvingReport"/> em CSV, uma linha por arquivo recuperado:
/// <code>
/// tool,image_filename,filename,start_offset,length
/// Scalpel,L0_Graphic.dd,00000002.png,5120000,12966639
/// </code>
/// tool e image_filename se repetem em todas as linhas para que os CSVs de várias
/// ferramentas e imagens possam ser empilhados em uma única tabela. As linhas saem
/// na mesma ordem do XML (por start_offset).
/// </summary>
public static class CarvingReportCsvWriter
{
    private static readonly IReadOnlyList<string> Header =
        ["tool", "image_filename", .. CsvOutput.FileColumns()];

    public static void Write(CarvingReport report, string outputPath)
    {
        var rows = report.CarvedFiles
            .OrderBy(f => f.StartOffset)
            .ThenBy(f => f.Filename, StringComparer.Ordinal)
            .Select(f => (IReadOnlyList<string?>)[report.Tool, report.ImageFilename, .. CsvOutput.FileValues(f)]);

        CsvOutput.Save(outputPath, Header, rows);
    }
}
