using System.Text;
using Models;

namespace Writers;

/// <summary>
/// Convenções comuns aos CSVs gerados: separador vírgula, cabeçalho na primeira linha,
/// UTF-8, e campo vazio para valor desconhecido (lido como NA no R).
/// </summary>
internal static class CsvOutput
{
    private static readonly char[] CharsThatRequireQuoting = [',', '"', '\r', '\n'];

    /// <summary>Grava o cabeçalho e as linhas, criando a pasta de destino se preciso.</summary>
    public static void Save(string outputPath, IReadOnlyList<string> header, IEnumerable<IReadOnlyList<string?>> rows)
    {
        string? directory = Path.GetDirectoryName(Path.GetFullPath(outputPath));
        if (directory is not null) Directory.CreateDirectory(directory);

        // Quebra de linha fixa para o arquivo sair igual em qualquer sistema operacional.
        using var writer = new StreamWriter(outputPath, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false))
        {
            NewLine = "\n",
        };

        writer.WriteLine(Line(header));
        foreach (IReadOnlyList<string?> row in rows)
        {
            if (row.Count != header.Count)
                throw new InvalidOperationException(
                    $"Linha com {row.Count} campos em um CSV de {header.Count} colunas ('{outputPath}').");
            writer.WriteLine(Line(row));
        }
    }

    /// <summary>Colunas de um arquivo: filename, start_offset, length e md5, com um prefixo opcional.</summary>
    public static IReadOnlyList<string> FileColumns(string prefix = "")
        => [prefix + "filename", prefix + "start_offset", prefix + "length", prefix + "md5"];

 
    public static IReadOnlyList<string?> FileValues(CarvedFile? file)
        => file is null
            ? new List<string?> { null, null, null, null }
            : new List<string?>
            {
            file.Filename,
            OutputFormat.Number(file.StartOffset),
            file.Length is long length ? OutputFormat.Number(length) : null,
            file.Hash
            };


    private static string Line(IEnumerable<string?> fields) => string.Join(',', fields.Select(Escape));

    // RFC 4180: campo com vírgula, aspas ou quebra de linha vai entre aspas, com as aspas duplicadas.
    private static string Escape(string? field)
    {
        if (string.IsNullOrEmpty(field)) return string.Empty;

        return field.IndexOfAny(CharsThatRequireQuoting) < 0
            ? field
            : '"' + field.Replace("\"", "\"\"") + '"';
    }
}
