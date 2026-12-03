using System.Xml;
using System.Xml.Linq;

namespace Regions.Data.Validation;

internal static class Guard
{
    public static void Positive(int value, string parameterName)
    {
        if (value <= 0)
        {
            throw new ArgumentOutOfRangeException(parameterName, value, "The value must be greater than zero.");
        }
    }

    public static void NotNullOrWhiteSpace(string? value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("The value cannot be null or empty.", parameterName);
        }
    }

    public static void ValidXml(string? value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        try
        {
            XDocument.Parse(value);
        }
        catch (XmlException)
        {
            throw new ArgumentException("The additional information is not valid XML.", parameterName);
        }
    }
}