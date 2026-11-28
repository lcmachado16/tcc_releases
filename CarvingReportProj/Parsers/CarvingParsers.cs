namespace Parsers;

/// <summary>
/// Ferramentas conhecidas. Para suportar uma nova, implemente <see cref="ICarvingParser"/>
/// e registre aqui.
/// </summary>
public static class CarvingParsers
{
    private static readonly ICarvingParser[] Parsers =
    {
        new ScalpelParser(),
        new ForemostParser(),
        new PhotoRecParser(),
    };

    public static IEnumerable<string> ToolNames => Parsers.Select(p => p.ToolName);

    public static ICarvingParser ForTool(string toolName)
    {
        foreach (var parser in Parsers)
        {
            if (string.Equals(parser.ToolName, toolName, StringComparison.OrdinalIgnoreCase))
            {
                return parser;
            }
        }

        throw new ArgumentException(
            $"Ferramenta desconhecida: '{toolName}'. Conhecidas: {string.Join(", ", ToolNames)}."
        );
    }
}