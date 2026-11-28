using System.Globalization;
using System.Xml.Linq;
using Models;

namespace Parsers;

/// <summary>
/// Lê o report.xml (DFXML) do PhotoRec.
/// </summary>
/// <remarks>
/// StartOffset é o img_offset do primeiro byte_run (o de offset 0 dentro do arquivo) e
/// Length é o filesize. O "len" do byte_run não é usado: ele vem arredondado para o
/// setor (ex.: filesize 12966639, len 12966912).
/// </remarks>
public sealed class PhotoRecParser : ICarvingParser
{
    public string ToolName => "PhotoRec";
    public string DefaultReportFileName => "report.xml";

    public CarvingReport Parse(string inputPath)
    {
        XElement? root = XDocument.Load(inputPath).Root;
        if (root is null || root.Name.LocalName != "dfxml")
            throw new FormatException("O arquivo não é um report.xml do PhotoRec: raiz <dfxml> não encontrada.");

        string? imagePath = Child(Child(root, "source"), "image_filename")?.Value;
        if (string.IsNullOrWhiteSpace(imagePath))
            throw new FormatException("<source>/<image_filename> não encontrado.");

        var files = new List<CarvedFile>();
        foreach (XElement fileObject in root.Elements().Where(e => e.Name.LocalName == "fileobject"))
        {
            string? filename = Child(fileObject, "filename")?.Value;
            string? filesize = Child(fileObject, "filesize")?.Value;

            XElement? firstRun = Child(fileObject, "byte_runs")?
                .Elements()
                .Where(e => e.Name.LocalName == "byte_run")
                .OrderBy(e => ParseLong(e.Attribute("offset")?.Value) ?? long.MaxValue)
                .FirstOrDefault();
            long? startOffset = ParseLong(firstRun?.Attribute("img_offset")?.Value);

            if (filename is null || startOffset is null)
                throw new FormatException("<fileobject> sem filename ou sem byte_run/img_offset.");

            files.Add(new CarvedFile(filename, startOffset.Value, ParseLong(filesize)));
        }

        return new CarvingReport(ToolName, Path.GetFileName(imagePath), files);
    }

    // Compara só o nome local para não depender do namespace declarado no DFXML.
    private static XElement? Child(XElement? parent, string localName)
        => parent?.Elements().FirstOrDefault(e => e.Name.LocalName == localName);

    private static long? ParseLong(string? text)
        => long.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out long value) ? value : null;
}
