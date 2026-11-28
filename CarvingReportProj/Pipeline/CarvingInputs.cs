using Parsers;

namespace Pipeline;

/// <summary>
/// Entrada do pipeline: o gabarito de uma imagem e os relatórios das ferramentas
/// executadas sobre ela.
/// </summary>
/// <remarks>
/// A classe é imutável, mas o método <see cref="AddTool(string,string)"/> retorna uma nova instância com a ferramenta adicionada.
/// </remarks>
/// <remarks>
///  Assume que o GroundTruth.xml está no mesmo diretório que o relatório da ferramenta, ou em um diretório acima.
/// </remarks>
public sealed class CarvingInputs
{
    private readonly List<(ICarvingParser Parser, string InputPath)> _tools = [];

    /// <param name="groundTruthPath">Caminho do GroundTruth.xml do dataset (ou da pasta que o contém).</param>
    public CarvingInputs(string groundTruthPath) => GroundTruthPath = groundTruthPath;

    public string GroundTruthPath { get; }
    public IReadOnlyList<(ICarvingParser Parser, string InputPath)> Tools => _tools;


    /// <param name="toolName">"scalpel", "foremost" ou "photorec".</param>
    /// <param name="inputPath">Relatório nativo da ferramenta, ou a pasta de saída que o contém.</param>
    public CarvingInputs AddTool(string toolName, string inputPath)
        => AddTool(CarvingParsers.ForTool(toolName), inputPath);

    /// <summary>Adiciona uma ferramenta por um parser próprio, sem registrá-lo em <see cref="CarvingParsers"/>.</summary>
    public CarvingInputs AddTool(ICarvingParser parser, string inputPath)
    {
    
        // pra nao repetir ferramenta pois geraria arquivos duplicados no output
        if (_tools.Any(t => string.Equals(t.Parser.ToolName, parser.ToolName, StringComparison.OrdinalIgnoreCase)))
        {
            throw new ArgumentException($"A ferramenta {parser.ToolName} foi informada mais de uma vez.");
        }

        _tools.Add((parser, inputPath));
        return this;
    }
}
