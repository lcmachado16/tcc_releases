using System.Security.Cryptography;
using Models;

namespace Pipeline.Steps;

/// <summary>
/// Calcula o MD5 de cada arquivo recuperado e o preenche em <see cref="CarvedFile.Hash"/>.
/// O arquivo é procurado pelo nome, a partir da pasta do relatório nativo da ferramenta
/// (as três ferramentas gravam em subpastas: jpg/, jpg-0-0/, recup_dir.1/). Se não for
/// encontrado, o hash fica nulo e a verificação de conteúdo desse arquivo sai como
/// não verificada. O gabarito não é tocado: seu hash vem do XML.
/// </summary>
public sealed class ComputeHashesStep : IStep<CarvedReports, CarvedReports>
{
    public CarvedReports Run(CarvedReports input, PipelineContext context)
    {
        var hashed = input.ToolReports
            .Select(report => report with
            {
                CarvedFiles = report.CarvedFiles
                    .Select(file => file with { Hash = HashOf(input.ToolDirectories[report.Tool], file.Filename) })
                    .ToList(),
            })
            .ToList();

        int missing = hashed.Sum(r => r.CarvedFiles.Count(f => f.Hash is null));
        if (missing > 0)
            Console.WriteLine($"ComputeHashes: {missing} arquivo(s) recuperado(s) não encontrado(s) em disco; hash omitido.");

        return input with { ToolReports = hashed };
    }

    private static string? HashOf(string directory, string filename)
    {
        string? path = Directory
            .EnumerateFiles(directory, filename, SearchOption.AllDirectories)
            .FirstOrDefault();
        if (path is null) return null;

        using FileStream stream = File.OpenRead(path);
        return Convert.ToHexString(MD5.HashData(stream)).ToLowerInvariant();
    }
}
