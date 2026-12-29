using System.Xml;

namespace DesignPatterns.FactoryMethod;

public class SchoolDocument : XmlDocument
{
    public override XmlElement CreateElement(string? prefix, string localName, string? namespaceURI)
    {
        XmlElement element = base.CreateElement(prefix, localName, namespaceURI);
        element.SetAttribute("school", "A");
        return element;
    }
}

public static class InDotNet
{
    public static string Run()
    {
        XmlDocument document = new SchoolDocument();
        return document.CreateElement("lesson").OuterXml;
    }
}
