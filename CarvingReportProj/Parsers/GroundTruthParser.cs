using System.Globalization;
using System.Xml.Linq;
using Models;

namespace Parsers;

/// <summary>
/// Lê o GroundTruth.xml do dataset e o converte para o mesmo modelo das ferramentas,
/// para que o gabarito possa ser comparado com os relatórios sem tratamento especial.
/// </summary>
/// <remarks>
/// As entradas "Fill" (preenchimento entre os arquivos) são ignoradas.
/// StartOffset = Start_Sector * sector_size. O elemento MD5, quando presente, vira Hash.
/// Elementos que o modelo não usa (Note, End_Sector, description, source) são ignorados.
/// </remarks>
public sealed class GroundTruthParser : ICarvingParser
{
    private const string FillEntryName = "Fill";

    public string ToolName => "GroundTruth";
    public string DefaultReportFileName => "GroundTruth.xml";

    public CarvingReport Parse(string inputPath)
    {
        XElement? root = XDocument.Load(inputPath).Root;

        if (root is null || root.Name.LocalName != "ground_truth")
        {
            throw new FormatException("O arquivo não é um GroundTruth.xml: raiz <ground_truth> não encontrada.");
        }

        string imageFilename =
            root.Element("image")?
            .Element("filename")?
            .Value
            ?? throw new FormatException("<image>/<filename> não encontrado.");

        long sectorSize = ParseNumber(root.Element("sector_size")?.Value, "sector_size");

        var files = new List<CarvedFile>();
        foreach (XElement entry in root.Element("entries")?.Elements("entry") ?? [])
        {
            string? name = entry.Element("File")?.Value;
            if (name is null || name == FillEntryName) continue;

            long startSector = ParseNumber(entry.Element("Start_Sector")?.Value, "Start_Sector");
            long size = ParseNumber(entry.Element("File_Size")?.Value, "File_Size");

            string? md5 = entry.Element("MD5")?.Value.Trim().ToLowerInvariant();
            if (md5 is not null && (md5.Length != 32 || !md5.All(Uri.IsHexDigit)))
                throw new FormatException($"MD5 inválido para '{name}': '{md5}'.");

            files.Add(new CarvedFile(name, startSector * sectorSize, size, md5));
        }

        return new CarvingReport(ToolName, Path.GetFileName(imageFilename), files);
    }

    // Os números do gabarito usam vírgula como separador de milhar ("12,966,639").
    private static long ParseNumber(string? text, string field)
        => long.TryParse(text, NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out long value)
            ? value
            : throw new FormatException($"Valor inválido em <{field}>: '{text}'.");
}
