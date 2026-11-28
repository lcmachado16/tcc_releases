using Models;

namespace Writers;

/// <summary>
/// Grava um <see cref="ComparisonReport"/> em CSV, uma linha por resultado:
/// <code>
/// tool,image_filename,detection,quality,content,ground_truth_filename,...,ground_truth_md5,carved_filename,...,carved_md5
/// Scalpel,L0_Graphic.dd,TP,over_carved,different,100_0018.tif,44547072,14969328,&lt;md5&gt;,00000003.tif,44547072,20222464,&lt;md5&gt;
/// Scalpel,L0_Graphic.dd,FN,,,02010025.pcx,23206912,806664,&lt;md5&gt;,,,,
/// </code>
/// Mesmos códigos do XML: detection TP | FP | FN; quality exact | over_carved | truncated | unknown;
/// content identical | different.
/// As colunas ground_truth_* ficam vazias em FP e as carved_* em FN.
/// </summary>
public static class ComparisonReportCsvWriter
{
    private static readonly IReadOnlyList<string> Header =
    [
        "tool", "image_filename", "detection", "quality", "content",
        .. CsvOutput.FileColumns("ground_truth_"),
        .. CsvOutput.FileColumns("carved_"),
    ];

    public static void Write(ComparisonReport report, string outputPath)
    {
        var rows = report.Results.Select(r => (IReadOnlyList<string?>)
        [
            report.Tool,
            report.ImageFilename,
            OutputFormat.Code(r.Detection),
            r.Quality is RecoveryQuality quality ? OutputFormat.Code(quality) : null,
            r.Content is ContentMatch content ? OutputFormat.Code(content) : null,
            .. CsvOutput.FileValues(r.GroundTruth),
            .. CsvOutput.FileValues(r.Carved),
        ]);

        CsvOutput.Save(outputPath, Header, rows);
    }
}
