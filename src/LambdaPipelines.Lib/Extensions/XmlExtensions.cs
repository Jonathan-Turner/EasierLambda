using System.Xml;
using System.Xml.Serialization;

namespace OMSIntegration.Lib.Extensions;

public static class XmlExtensions
{
    private static readonly XmlWriterSettings _settings = new XmlWriterSettings
    {
        OmitXmlDeclaration = true, // Suppress the XML declaration
        Indent = true, // Optional: Indent the XML for readability
        NewLineHandling = NewLineHandling.Replace, // Handle new lines correctly
        NewLineChars = "\n" // Use LF for new lines
    };

    public static string ToXml<T>(this T obj)
    {
        var xmlSerializer = new XmlSerializer(typeof(T));

        using var stringWriter = new StringWriter();
        using var xmlWriter = XmlWriter.Create(stringWriter, _settings);

        var ns = new XmlSerializerNamespaces();
        ns.Add("", ""); // suppress xmlns:xsi and xmlns:xsd

        xmlSerializer.Serialize(xmlWriter, obj, ns);

        return stringWriter.ToString();
    }

    public static T FromXml<T>(string xml) where T : class
    {
        var serializer = new XmlSerializer(typeof(T));
        using var reader = new StringReader(xml);

        return serializer.Deserialize(reader) as T
            ?? throw new InvalidOperationException($"Deserialization resulted in null for type {typeof(T).Name}");
    }
}
