using System.Text;
using System.Xml;
using System.Xml.Linq;
using Models;

namespace Writers;

/// <summary>Convenções comuns aos XMLs gerados: gravação e campos de arquivo.</summary>
internal static class XmlOutput
{
    /// <summary>Grava o documento em UTF-8 indentado, criando a pasta de destino se preciso.</summary>
    public static void Save(XDocument document, string outputPath)
    {
        string? directory = Path.GetDirectoryName(Path.GetFullPath(outputPath));
        if (directory is not null) Directory.CreateDirectory(directory);

        var settings = new XmlWriterSettings
        {
            Indent = true,
            Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
        };

        using var writer = XmlWriter.Create(outputPath, settings);
        document.Save(writer);
    }

    /// <summary>filename, start_offset e, quando conhecidos, length e hash.</summary>
    public static IEnumerable<XElement> FileFields(CarvedFile file)
    {
        yield return new XElement("filename", file.Filename);
        yield return new XElement("start_offset", OutputFormat.Number(file.StartOffset));
        if (file.Length is long length)
            yield return new XElement("length", OutputFormat.Number(length));
        if (file.Hash is string hash)
            yield return new XElement("hash", new XAttribute("algorithm", "md5"), hash);
    }
}
