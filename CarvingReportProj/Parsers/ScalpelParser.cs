using System.Globalization;
using System.Text.RegularExpressions;
using Models;

namespace Parsers;

/// <summary>
/// Lê o audit.txt do Scalpel.
/// </summary>
public sealed class ScalpelParser : ICarvingParser
{
    private const string TableHeader = "The following files were carved:";


    // Regex para a linha "Opening target ...".
    private static readonly Regex TargetRegex = new(
        @"^Opening target ""(?<path>.+)""\s*$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    /// <summary>
    /// Linha da tabela de arquivos recuperados.
    /// </summary>
    /// <example>
    ///      File            Start       Chop    Length      Extracted From
    ///      00000002.png    5120000     NO      12966639    L0_Graphic.dd
    /// </example>  
    private static readonly Regex CarvedLineRegex = new(
        @"^\s*(?<file>\S+)\s+(?<start>\d+)\s+(?<chop>YES|NO)\s+(?<length>\d+)\s+(?<from>.+?)\s*$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public string ToolName => "Scalpel";
    public string DefaultReportFileName => "audit.txt";

    public CarvingReport Parse(string inputPath)
    {
        var files = new List<CarvedFile>();
        string? imageFilename = null;
        bool inTable = false;

        foreach (string line in File.ReadLines(inputPath))
        {
            if (!inTable)
            {
                var target = TargetRegex.Match(line);
                if (target.Success)
                    imageFilename ??= Path.GetFileName(target.Groups["path"].Value);
                else if (line.StartsWith(TableHeader, StringComparison.Ordinal))
                    inTable = true;
                continue;
            }

            // A tabela termina na linha "Completed at ...".
            if (line.StartsWith("Completed at", StringComparison.Ordinal))
                inTable = false;

            var match = CarvedLineRegex.Match(line);
            if (!match.Success) continue;

            imageFilename ??= match.Groups["from"].Value;
            files.Add(new CarvedFile(
                Filename: match.Groups["file"].Value,
                StartOffset: long.Parse(match.Groups["start"].Value, CultureInfo.InvariantCulture),
                Length: long.Parse(match.Groups["length"].Value, CultureInfo.InvariantCulture)));
        }

        if (imageFilename is null)
            throw new FormatException(
                "O arquivo não parece ser um audit.txt do Scalpel: não há linha 'Opening target' nem arquivos recuperados.");

        return new CarvingReport(ToolName, imageFilename, files);
    }
}
