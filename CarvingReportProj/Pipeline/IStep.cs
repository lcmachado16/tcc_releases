namespace Pipeline;

/// <summary>
/// Um passo do processamento: recebe um valor e devolve outro. Passos são independentes
/// entre si e só se conhecem pelos tipos de entrada e saída.
/// </summary>
/// <typeparam name="TIn">O que o passo recebe.</typeparam>
/// <typeparam name="TOut">O que o passo devolve (o mesmo tipo, em passos como WriteCsv).</typeparam>
public interface IStep<in TIn, out TOut>
{
    TOut Run(TIn input, PipelineContext context);
}

/// <summary>Configuração compartilhada por todos os passos de uma execução.</summary>
/// <param name="OutputDirectory">Pasta onde os passos de gravação escrevem.</param>
public sealed record PipelineContext(string OutputDirectory);

public static class StepComposition
{
    /// <summary>
    /// Compõe dois passos em um: a saída de <paramref name="first"/> é a entrada de
    /// <paramref name="next"/>. O compilador só aceita a composição se os tipos encaixam.
    /// Nada executa aqui; a cadeia roda quando Run é chamado no passo resultante.
    /// </summary>
    public static IStep<TIn, TOut> Combine<TIn, TMiddle, TOut>(
        this IStep<TIn, TMiddle> first,
        IStep<TMiddle, TOut> next)
        => new CombinedStep<TIn, TMiddle, TOut>(first, next);

    private sealed class CombinedStep<TIn, TMiddle, TOut>(IStep<TIn, TMiddle> first, IStep<TMiddle, TOut> next)
        : IStep<TIn, TOut>
    {
        public TOut Run(TIn input, PipelineContext context)
            => next.Run(first.Run(input, context), context);
    }
}
