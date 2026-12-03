using System.Globalization;
using System.Xml.Linq;
using Regions.API.DTOs;

namespace Regions.API.Validators;

public static class XmlAdditionalInformation
{
    public static string ToXml(AdditionalInformationDto information)
    {
        var element = new XElement("Info",
            new XElement("Superficie", information.Superficie.ToString(CultureInfo.InvariantCulture)),
            new XElement("Poblacion",
                new XAttribute("Densidad", information.Densidad.ToString(CultureInfo.InvariantCulture)),
                information.Poblacion));

        return element.ToString(SaveOptions.DisableFormatting);
    }

    public static AdditionalInformationDto? FromXml(string? xml)
    {
        if (string.IsNullOrWhiteSpace(xml))
        {
            return null;
        }

        var root = XDocument.Parse(xml).Root;
        if (root is null)
        {
            return null;
        }

        var superficie = root.Element("Superficie")?.Value;
        var poblacion = root.Element("Poblacion");
        if (superficie is null || poblacion is null)
        {
            return null;
        }

        return new AdditionalInformationDto
        {
            Superficie = decimal.Parse(superficie, CultureInfo.InvariantCulture),
            Poblacion = int.Parse(poblacion.Value, CultureInfo.InvariantCulture),
            Densidad = decimal.Parse(poblacion.Attribute("Densidad")?.Value ?? "0", CultureInfo.InvariantCulture)
        };
    }
}