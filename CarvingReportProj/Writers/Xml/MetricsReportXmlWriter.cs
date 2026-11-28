using System.Xml.Linq;
using Analysis;
using Models;

namespace Writers;

/// <summary>
/// Grava um <see cref="MetricsReport"/>:
/// <code>
/// &lt;metrics_report format_version="1.1"&gt;
///   &lt;image_filename&gt;L0_Graphic.dd&lt;/image_filename&gt;
///   &lt;matching_criterion&gt;start_offset&lt;/matching_criterion&gt;
///   &lt;tools&gt;
///     &lt;tool name="Scalpel"&gt;
///       &lt;ground_truth_files&gt;6&lt;/ground_truth_files&gt;
///       &lt;carved_files&gt;4&lt;/carved_files&gt;
///       &lt;true_positives&gt;4&lt;/true_positives&gt;
///       ...
///     &lt;/tool&gt;
///   &lt;/tools&gt;
/// &lt;/metrics_report&gt;
/// </code>
/// Uma métrica que não pode ser calculada tem o elemento omitido. Os elementos são as
/// métricas do conjunto usado, na ordem dele; nomes e fórmulas estão em
/// <see cref="MetricSets"/>.
/// </summary>
public static class MetricsReportXmlWriter
{
    public const string FormatVersion = "1.1";

    public static XDocument ToXml(MetricsReport report)
        => new(
            new XElement("metrics_report",
                new XAttribute("format_version", FormatVersion),
                new XElement("image_filename", report.ImageFilename),
                new XElement("matching_criterion", ReportComparer.MatchingCriterion),
                new XElement("tools", report.Tools.Select(ToXml))));

    public static void Write(MetricsReport report, string outputPath)
        => XmlOutput.Save(ToXml(report), outputPath);

    private static XElement ToXml(ToolMetrics metrics)
    {
        var element = new XElement("tool", new XAttribute("name", metrics.Tool));

        foreach (var (name, value) in metrics.Values)
        {
            if (OutputFormat.Number(value) is string text)
                element.Add(new XElement(name, text));
        }

        return element;
    }
}
