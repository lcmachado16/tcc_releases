using System.Globalization;
using System.Text.RegularExpressions;
using Models;

namespace Parsers;

/// <summary>
/// Lê o audit.txt do Foremost.
/// </summary>
/// <remarks>
/// O audit.txt só informa o tamanho arredondado ("130 KB", "19 MB"), então o tamanho exato
/// é lido do próprio arquivo recuperado, procurado a partir da pasta onde está o audit.txt
/// (o Foremost grava em subpastas por tipo: gif/, jpg/, ...). Se o arquivo recuperado não
/// estiver lá, Length fica nulo em vez de receber um valor aproximado.
/// </remarks>
public sealed class ForemostParser : ICarvingParser
{
    // File: L0_Graphic.dd
    private static readonly Regex ImageRegex = new(
        @"^File:\s+(?<path>.+?)\s*$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    // Num   Name (bs=512)     Size     File Offset   Comment
    // 0:    00126243.gif      130 KB   64636416
    private static readonly Regex CarvedLineRegex = new(
        @"^\s*\d+:\s+(?<file>\S+)\s+\d+\s+\S+\s+(?<offset>\d+)(\s|$)",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public string ToolName => "Foremost";
    public string DefaultReportFileName => "audit.txt";

    public CarvingReport Parse(string inputPath)
    {
        string outputDir = Path.GetDirectoryName(Path.GetFullPath(inputPath))!;
        var files = new List<CarvedFile>();
        string? imageFilename = null;

        foreach (string line in File.ReadLines(inputPath))
        {
            var image = ImageRegex.Match(line);
            if (image.Success)
            {
                imageFilename ??= Path.GetFileName(image.Groups["path"].Value);
                continue;
            }

            var match = CarvedLineRegex.Match(line);
            if (!match.Success) continue;

            string filename = match.Groups["file"].Value;
            files.Add(new CarvedFile(
                Filename: filename,
                StartOffset: long.Parse(match.Groups["offset"].Value, CultureInfo.InvariantCulture),
                Length: FindExactLength(outputDir, filename)));
        }

        if (imageFilename is null)
            throw new FormatException(
                "O arquivo não parece ser um audit.txt do Foremost: não há linha 'File:'.");

        return new CarvingReport(ToolName, imageFilename, files);
    }

    private static long? FindExactLength(string outputDir, string filename)
    {
        string? path = Directory
            .EnumerateFiles(outputDir, filename, SearchOption.AllDirectories)
            .FirstOrDefault();

        return path is null ? null : new FileInfo(path).Length;
    }
}
