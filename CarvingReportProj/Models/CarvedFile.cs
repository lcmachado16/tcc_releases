namespace Models;

/// <summary>
/// Um arquivo recuperado por uma ferramenta de carving, no formato comum a todas elas.
/// </summary>
public sealed record CarvedFile(

    /// <summary>Nome que a ferramenta deu ao arquivo recuperado.</summary>
    string Filename,

    ///<summary>" Posição, em bytes, do início do arquivo dentro da imagem.</summary>
    long StartOffset,


    ///<summary>
    /// Tamanho em bytes. Nulo quando o relatório da ferramenta não informa o valor exato
    /// (o audit.txt do Foremost só traz o tamanho arredondado em KB/MB).
    /// </summary>
    long? Length,

    ///<summary>
    /// MD5 do conteúdo, em hexadecimal minúsculo. No gabarito vem do XML; nos arquivos
    /// recuperados é calculado pelo passo ComputeHashes. Nulo quando não é conhecido.
    /// </summary>
    string? Hash = null
);
