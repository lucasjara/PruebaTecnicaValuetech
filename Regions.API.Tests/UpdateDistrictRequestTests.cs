using System.ComponentModel.DataAnnotations;
using Regions.API.DTOs;
using Xunit;

namespace Regions.API.Tests;

public sealed class UpdateDistrictRequestTests
{
    [Fact]
    public void Validation_Fails_ForInvalidValues()
    {
        var request = new UpdateDistrictRequest
        {
            IdDistrict = 0,
            Superficie = -1,
            Poblacion = -1,
            Densidad = -1
        };

        var context = new ValidationContext(request);
        var results = new List<ValidationResult>();

        Assert.False(Validator.TryValidateObject(request, context, results, validateAllProperties: true));
        Assert.Equal(4, results.Count);
    }

    [Fact]
    public void Validation_Passes_ForValidValues()
    {
        var request = new UpdateDistrictRequest
        {
            IdDistrict = 15101,
            Superficie = 4799.4m,
            Poblacion = 241653,
            Densidad = 51.6m
        };

        var context = new ValidationContext(request);
        var results = new List<ValidationResult>();

        Assert.True(Validator.TryValidateObject(request, context, results, validateAllProperties: true));
        Assert.Empty(results);
    }
}