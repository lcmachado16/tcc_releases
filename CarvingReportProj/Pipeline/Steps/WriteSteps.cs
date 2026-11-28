using Models;

namespace Pipeline.Steps;

/// <summary>
/// Grava em XML o valor que passa pela cadeia e o devolve inalterado. Serve para qualquer
/// tipo que saiba se gravar (<see cref="IWritable"/>), em qualquer ponto da cadeia.
/// </summary>
public sealed class WriteXml<T> : IStep<T, T> where T : IWritable
{
    public T Run(T input, PipelineContext context)
    {
        WriteLog.Written(input.WriteXml(context.OutputDirectory));
        return input;
    }
}

/// <summary>Grava em CSV o valor que passa pela cadeia e o devolve inalterado.</summary>
public sealed class WriteCsv<T> : IStep<T, T> where T : IWritable
{
    public T Run(T input, PipelineContext context)
    {
        WriteLog.Written(input.WriteCsv(context.OutputDirectory));
        return input;
    }
}

internal static class WriteLog
{
    public static void Written(IEnumerable<string> paths)
    {
        foreach (string path in paths)
        {
            Console.WriteLine($"gravado: {path}");
        }
    }
}
