using Analysis;
using Models;

namespace Pipeline.Steps;

/// <summary>Classifica cada arquivo de cada ferramenta contra o gabarito (TP/FP/FN e qualidade).</summary>
public sealed class CompareWithGroundTruthStep : IStep<CarvedReports, Comparisons>
{
    public Comparisons Run(CarvedReports input, PipelineContext context)
        => new(
            input.GroundTruth.ImageFilename,
            input.ToolReports.Select(report => ReportComparer.Compare(report, input.GroundTruth)).ToList());
}
