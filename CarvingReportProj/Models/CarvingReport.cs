namespace Models;

/// <summary>
/// Resultado de uma execução de uma ferramenta sobre uma imagem, já no formato comum.
/// </summary>
/// <param name="Tool">"Scalpel", "Foremost", "PhotoRec" ou "GroundTruth".</param>
/// <param name="ImageFilename">Nome da imagem analisada, sem o diretório (ex.: "L0_Graphic.dd").</param>
/// <param name="CarvedFiles">Arquivos recuperados.</param>
public sealed record CarvingReport(
    string Tool,
    string ImageFilename,
    IReadOnlyList<CarvedFile> CarvedFiles);
