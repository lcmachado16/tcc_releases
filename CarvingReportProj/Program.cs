using Models;
using Pipeline;
using Pipeline.Steps;

const string OutputRoot = "out";

var experiments = new Experiment[]
{
    // new("L0",      "experimento/GroundTruths/L0_GroundTruth.xml",         "experimento/outputs/crefs_L0_Graphic_outputs_01"),
    // new("L1",      "experimento/GroundTruths/L1_Dataset_GroundTruth.xml", "experimento/outputs/crefs_L1_Graphic_outputs_01"),
    // new("L2",      "experimento/GroundTruths/L2_Dataset_GroundTruth.xml", "experimento/outputs/crefs_L2_Graphic_outputs_01"),
    // new("L3",      "experimento/GroundTruths/L3_Dataset_GroundTruth.xml", "experimento/outputs/crefs_L3_Graphic_outputs_01"),
    // new("L4",      "experimento/GroundTruths/L4_Dataset_GroundTruth.xml", "experimento/outputs/crefs_L4_Graphic_outputs_01"),
    // new("L5",      "experimento/GroundTruths/L5_Dataset_GroundTruth.xml", "experimento/outputs/crefs_L5_Graphic_outputs_01"),
    new("DFTT_11", "experimento/GroundTruths/dftti11GroundTruth.xml",     "experimento/outputs/DFTT_11-carve-fat_outputs_01"),
};

var tools = new string[] { "scalpel", "foremost", "photorec" };
var paths = new List<string>();

var pipeline = new ParseReports()
    .Combine(new ComputeHashesStep())
    .Combine(new WriteXml<CarvedReports>())
    .Combine(new CompareWithGroundTruthStep())
    .Combine(new WriteXml<Comparisons>())
    .Combine(new WriteCsv<Comparisons>())
    .Combine(new CalculateMetrics())
    .Combine(new WriteCsv<MetricsReport>());

var failed = new List<string>();

foreach (var experiment in experiments)
{
    Console.WriteLine($"== {experiment.Name}");

    try
    {
        var inputs = new CarvingInputs(experiment.GroundTruth)
            .AddTool("scalpel", Path.Combine(experiment.Outputs, "scalpel"))
            .AddTool("foremost", Path.Combine(experiment.Outputs, "foremost"))
            .AddTool("photorec", Path.Combine(experiment.Outputs, "photorec", "recup_dir.1"));

        pipeline.Run(inputs, new PipelineContext(Path.Combine(OutputRoot, experiment.Name)));
    }
    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException
                                   or FormatException or InvalidOperationException or ArgumentException)
    {
        Console.Error.WriteLine($"Erro em {experiment.Name}: {ex.Message}");
        failed.Add(experiment.Name);
    }
}

if (failed.Count > 0)
{
    Console.Error.WriteLine($"Falharam: {string.Join(", ", failed)}");
    return 1;
}

return 0;

record Experiment(string Name, string GroundTruth, string Outputs);