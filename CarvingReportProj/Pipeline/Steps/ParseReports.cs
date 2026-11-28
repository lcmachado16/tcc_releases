using System.Xml;
using Models;
using Parsers;

namespace Pipeline.Steps;

/// <summary>Converte o gabarito e o relatório nativo de cada ferramenta para o modelo comum.</summary>
public sealed class ParseReports : IStep<CarvingInputs, CarvedReports>
{
    public CarvedReports Run(CarvingInputs input, PipelineContext context)
    {
        if (input.Tools.Count == 0)
            throw new InvalidOperationException("Nenhuma ferramenta foi informada. Use AddTool em CarvingInputs.");

        CarvingReport groundTruth = Parse(new GroundTruthParser(), input.GroundTruthPath).Report;

        var toolReports = new List<CarvingReport>();
        var directories = new Dictionary<string, string>();
        foreach (var (parser, inputPath) in input.Tools)
        {
            var (report, reportPath) = Parse(parser, inputPath);
            toolReports.Add(report);
            directories[report.Tool] = Path.GetDirectoryName(Path.GetFullPath(reportPath))!;
        }

        return new CarvedReports(groundTruth, toolReports, directories);
    }

    private static (CarvingReport Report, string ReportPath) Parse(ICarvingParser parser, string inputPath)
    {
        string reportPath = ResolveReportPath(parser, inputPath);
        try
        {
            return (parser.Parse(reportPath), reportPath);
        }
        catch (Exception ex) when (ex is FormatException or XmlException)
        {
            throw new FormatException($"{parser.ToolName} ('{reportPath}'): {ex.Message}", ex);
        }
    }

    private static string ResolveReportPath(ICarvingParser parser, string inputPath)
    {
        if (Directory.Exists(inputPath))
        {
            string candidate = Path.Combine(inputPath, parser.DefaultReportFileName);
            return File.Exists(candidate)
                ? candidate
                : throw new FileNotFoundException(
                    $"{parser.ToolName}: '{inputPath}' é uma pasta e não contém '{parser.DefaultReportFileName}'.");
        }

        return File.Exists(inputPath)
            ? inputPath
            : throw new FileNotFoundException($"{parser.ToolName}: relatório não encontrado: '{inputPath}'.");
    }
}
