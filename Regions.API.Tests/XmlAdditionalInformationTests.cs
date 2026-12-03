using Regions.API.DTOs;
using Regions.API.Validators;
using Xunit;

namespace Regions.API.Tests;

public sealed class XmlAdditionalInformationTests
{
    [Fact]
    public void ToXml_UsesInvariantCulture()
    {
        var xml = XmlAdditionalInformation.ToXml(new AdditionalInformationDto
        {
            Superficie = 4799.4m,
            Poblacion = 241653,
            Densidad = 51.6m
        });

        Assert.Contains("<Superficie>4799.4</Superficie>", xml);
        Assert.Contains("Densidad=\"51.6\"", xml);
        Assert.Contains(">241653<", xml);
    }

    [Fact]
    public void FromXml_ParsesValues()
    {
        var xml = "<Info><Superficie>4799.4</Superficie><Poblacion Densidad=\"51.6\">241653</Poblacion></Info>";

        var result = XmlAdditionalInformation.FromXml(xml);

        Assert.NotNull(result);
        Assert.Equal(4799.4m, result!.Superficie);
        Assert.Equal(241653, result.Poblacion);
        Assert.Equal(51.6m, result.Densidad);
    }

    [Fact]
    public void FromXml_ReturnsNull_ForNullOrWhitespace()
    {
        Assert.Null(XmlAdditionalInformation.FromXml(null));
        Assert.Null(XmlAdditionalInformation.FromXml("   "));
    }

    [Fact]
    public void RoundTrip_PreservesValues()
    {
        var original = new AdditionalInformationDto { Superficie = 12.3m, Poblacion = 45, Densidad = 6.7m };

        var result = XmlAdditionalInformation.FromXml(XmlAdditionalInformation.ToXml(original));

        Assert.Equal(original.Superficie, result!.Superficie);
        Assert.Equal(original.Poblacion, result.Poblacion);
        Assert.Equal(original.Densidad, result.Densidad);
    }
}