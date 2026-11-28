namespace Models;

/// <summary>
/// Resultado de uma etapa que sabe se gravar na pasta de saída, em XML e em CSV.
/// Cada tipo decide seus nomes de arquivo; o formato em si fica nas classes de Writers.
/// </summary>
public interface IWritable
{
    /// <returns>Os caminhos dos arquivos gravados.</returns>
    IReadOnlyList<string> WriteXml(string outputDirectory);

    /// <returns>Os caminhos dos arquivos gravados.</returns>
    IReadOnlyList<string> WriteCsv(string outputDirectory);
}
