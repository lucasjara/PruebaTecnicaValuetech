using Regions.Data.Validation;
using Xunit;

namespace Regions.Data.Tests;

public sealed class GuardTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Positive_Throws_ForNonPositiveValues(int value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.Positive(value, "value"));
    }

    [Fact]
    public void Positive_DoesNotThrow_ForPositiveValue()
    {
        Guard.Positive(1, "value");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void NotNullOrWhiteSpace_Throws_ForInvalidValues(string? value)
    {
        Assert.Throws<ArgumentException>(() => Guard.NotNullOrWhiteSpace(value, "value"));
    }

    [Fact]
    public void ValidXml_Throws_ForMalformedXml()
    {
        Assert.Throws<ArgumentException>(() => Guard.ValidXml("<Info><Superficie>", "value"));
    }

    [Fact]
    public void ValidXml_DoesNotThrow_ForWellFormedXml()
    {
        Guard.ValidXml("<Info><Superficie>4799.4</Superficie></Info>", "value");
    }
}