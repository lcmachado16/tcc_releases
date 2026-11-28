namespace Writers;

/// <summary>
/// Layout da pasta de saída, em um lugar só:
/// <code>
/// reports/&lt;ferramenta&gt;.xml|csv      (e groundtruth.xml|csv)
/// comparisons/&lt;ferramenta&gt;.xml|csv
/// metrics.xml|csv
/// </code>
/// </summary>
internal static class OutputLayout
{
    public static string ReportPath(string outputDirectory, string tool, string extension)
        => Path.Combine(outputDirectory, "reports", FileNameFor(tool) + extension);

    public static string ComparisonPath(string outputDirectory, string tool, string extension)
        => Path.Combine(outputDirectory, "comparisons", FileNameFor(tool) + extension);

    public static string MetricsPath(string outputDirectory, string extension)
        => Path.Combine(outputDirectory, "metrics" + extension);

    // "Scalpel" -> "scalpel"
    private static string FileNameFor(string tool) => tool.ToLowerInvariant();
}
