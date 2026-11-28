using System.Xml.Linq;
using Models;

namespace Writers;

/// <summary>
/// Grava um <see cref="CarvingReport"/> no formato XML padronizado:
/// <code>
/// &lt;carving_report format_version="1.0"&gt;
///   &lt;tool&gt;Scalpel&lt;/tool&gt;
///   &lt;image_filename&gt;L0_Graphic.dd&lt;/image_filename&gt;
///   &lt;carved_files count="4"&gt;
///     &lt;carved_file&gt;
///       &lt;filename&gt;00000002.png&lt;/filename&gt;
///       &lt;start_offset&gt;5120000&lt;/start_offset&gt;
///       &lt;length&gt;12966639&lt;/length&gt;
///     &lt;/carved_file&gt;
///   &lt;/carved_files&gt;
/// &lt;/carving_report&gt;
/// </code>
/// Offsets e tamanhos são em bytes. O elemento length é omitido quando o tamanho exato
/// não é conhecido. Os arquivos saem ordenados por start_offset, qualquer que seja a
/// ordem do relatório original.
/// </summary>
public static class CarvingReportXmlWriter
{
    // Incrementar quando o formato mudar (ex.: ao adicionar o hash MD5).
    public const string FormatVersion = "1.1";

    public static XDocument ToXml(CarvingReport report)
    {
        var files = report.CarvedFiles
            .OrderBy(f => f.StartOffset)
            .ThenBy(f => f.Filename, StringComparer.Ordinal)
            .Select(f => new XElement("carved_file", XmlOutput.FileFields(f)));

        return new XDocument(
            new XElement("carving_report",
                new XAttribute("format_version", FormatVersion),
                new XElement("tool", report.Tool),
                new XElement("image_filename", report.ImageFilename),
                new XElement("carved_files",
                    new XAttribute("count", report.CarvedFiles.Count),
                    files)));
    }

    public static void Write(CarvingReport report, string outputPath)
        => XmlOutput.Save(ToXml(report), outputPath);
}
