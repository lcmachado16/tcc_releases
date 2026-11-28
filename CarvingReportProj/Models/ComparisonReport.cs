namespace Models;

/// <summary>Resultado da detecção de um arquivo, em relação ao gabarito.</summary>
public enum Detection
// Ok, mas qual o criterio
{
    /// <summary>A ferramenta recuperou um arquivo que começa onde começa um arquivo do gabarito.</summary>
    TruePositive,

    /// <summary>A ferramenta recuperou um arquivo que não corresponde a nenhum arquivo do gabarito.</summary>
    FalsePositive,

    /// <summary>Um arquivo do gabarito não foi recuperado.</summary>
    FalseNegative,
}

/// <summary>
/// Qualidade da recuperação de um verdadeiro positivo, pela comparação dos tamanhos.
/// Compara só tamanhos; o conteúdo é verificado à parte, por <see cref="ContentMatch"/>.
/// </summary>
public enum RecoveryQuality
{
    /// <summary>Mesmo tamanho do original.</summary>
    Exact,

    /// <summary>Maior que o original: contém o arquivo inteiro mais dados excedentes.</summary>
    OverCarved,

    /// <summary>Menor que o original: só o começo do arquivo foi recuperado.</summary>
    Truncated,

    /// <summary>O tamanho do arquivo recuperado (ou do original) não é conhecido.</summary>
    Unknown,
}

/// <summary>
/// Verificação de conteúdo de um verdadeiro positivo, pelo hash do arquivo recuperado
/// contra o hash do gabarito.
/// </summary>
public enum ContentMatch
{
    /// <summary>Hashes iguais: o arquivo recuperado é byte a byte o original.</summary>
    Identical,

    /// <summary>Hashes diferentes: o conteúdo difere em ao menos um byte.</summary>
    Different,
}

/// <summary>
/// Uma linha da comparação: um par gabarito/recuperado (TP), só o recuperado (FP)
/// ou só o gabarito (FN).
/// </summary>
/// <param name="Quality">Preenchido apenas para verdadeiros positivos.</param>
/// <param name="Content">
/// Preenchido apenas para verdadeiros positivos em que os dois hashes são conhecidos.
/// </param>
public sealed record ComparisonResult(
    Detection Detection,                    // Tipo de detecção (TP, FP, FN)
    RecoveryQuality? Quality,               //  Exact, OverCarved, Truncated, Unknown
    ContentMatch? Content,                  // Identical, Different, null
    CarvedFile? GroundTruth,                // Arquivo do gabarito
    CarvedFile? Carved                      // Arquivo recuperado pela ferramenta
); 

/// <summary>Comparação do relatório de uma ferramenta com o gabarito da mesma imagem.</summary>
public sealed record ComparisonReport(
    string Tool,
    string ImageFilename,
    IReadOnlyList<ComparisonResult> Results);
