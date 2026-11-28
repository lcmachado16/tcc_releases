
public class Experimento
{
    public string Nome { get; set; }
    public string GroundTruthPath { get; set; }
    public string OutputPath { get; set; }

    public Experimento(string nome, string groundTruthPath, string outputPath)
    {
        Nome = nome;
        GroundTruthPath = groundTruthPath;
        OutputPath = outputPath;
    }

    public override string ToString()
    {
        return $"Experimento: {Nome}, GroundTruth: {GroundTruthPath}, Output: {OutputPath}";
    }
}