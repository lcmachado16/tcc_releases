using Models;

namespace Parsers;

/// <summary>
/// Converte o relatório nativo de uma ferramenta de carving para o modelo comum.
/// </summary>
public interface ICarvingParser
{
    string ToolName { get; }

    /// <summary>Nome do relatório dentro da pasta de saída da ferramenta (ex.: "audit.txt").</summary>
    string DefaultReportFileName { get; }

    /// <param name="inputPath">Caminho do relatório nativo (audit.txt, report.xml, ...).</param>
    /// <exception cref="FormatException">O arquivo não tem o formato esperado para a ferramenta.</exception>
    CarvingReport Parse(string inputPath);
}
