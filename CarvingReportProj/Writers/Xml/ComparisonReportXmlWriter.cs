using System.Xml.Linq;
using Analysis;
using Models;

namespace Writers;

/// <summary>
/// Grava um <see cref="ComparisonReport"/>:
/// <code>
/// &lt;comparison_report format_version="1.0"&gt;
///   &lt;tool&gt;Scalpel&lt;/tool&gt;
///   &lt;image_filename&gt;L0_Graphic.dd&lt;/image_filename&gt;
///   &lt;matching_criterion&gt;start_offset&lt;/matching_criterion&gt;
///   &lt;results count="6"&gt;
///     &lt;result detection="TP" quality="over_carved" content="different"&gt;
///       &lt;ground_truth&gt; filename, start_offset, length &lt;/ground_truth&gt;
///       &lt;carved&gt; filename, start_offset, length &lt;/carved&gt;
///     &lt;/result&gt;
///     &lt;result detection="FN"&gt; &lt;ground_truth&gt;...&lt;/ground_truth&gt; &lt;/result&gt;
///     &lt;result detection="FP"&gt; &lt;carved&gt;...&lt;/carved&gt; &lt;/result&gt;
///   &lt;/results&gt;
/// &lt;/comparison_report&gt;
/// </code>
/// detection: TP | FP | FN. quality (só em TP): exact | over_carved | truncated | unknown.
/// content (só em TP com os dois hashes): identical | different.
/// </summary>
public static class ComparisonReportXmlWriter
{
    public const string FormatVersion = "1.1";

    public static XDocument ToXml(ComparisonReport report)
        => new(
            new XElement("comparison_report",
                new XAttribute("format_version", FormatVersion),
                new XElement("tool", report.Tool),
                new XElement("image_filename", report.ImageFilename),
                new XElement("matching_criterion", ReportComparer.MatchingCriterion),
                new XElement("results",
                    new XAttribute("count", report.Results.Count),
                    report.Results.Select(ToXml))));

    public static void Write(ComparisonReport report, string outputPath)
        => XmlOutput.Save(ToXml(report), outputPath);

    private static XElement ToXml(ComparisonResult result)
    {
        var element = new XElement("result", new XAttribute("detection", OutputFormat.Code(result.Detection)));

        if (result.Quality is RecoveryQuality quality)
            element.Add(new XAttribute("quality", OutputFormat.Code(quality)));
        if (result.Content is ContentMatch content)
            element.Add(new XAttribute("content", OutputFormat.Code(content)));
        if (result.GroundTruth is not null)
            element.Add(new XElement("ground_truth", XmlOutput.FileFields(result.GroundTruth)));
        if (result.Carved is not null)
            element.Add(new XElement("carved", XmlOutput.FileFields(result.Carved)));

        return element;
    }
}
