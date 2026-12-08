using System.ComponentModel.DataAnnotations;
using RealtorWeb.Features.Properties.Create;

namespace RealtorWeb.Tests;

public class PropertyCreateRulesTests
{
    [Theory]
    [InlineData("Available")]
    [InlineData("Rented")]
    [InlineData("Maintenance")]
    public void IsStatusValid_AceptaEstadosPermitidos(string status)
    {
        Assert.True(PropertyCreateRules.IsStatusValid(status));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Unavailable")]
    public void IsStatusValid_RechazaEstadosInvalidos(string? status)
    {
        Assert.False(PropertyCreateRules.IsStatusValid(status));
    }

    [Fact]
    public void IsImageValid_AceptaPngEnLimite()
    {
        var image = new PropertyCreateImageMetadata("property.png", "image/png", PropertyCreateRules.MaximumImageSize);
        var signature = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };

        Assert.True(PropertyCreateRules.IsImageValid(image, signature));
    }

    [Fact]
    public void IsImageValid_AceptaJpegEnLimite()
    {
        var image = new PropertyCreateImageMetadata("property.jpeg", "image/jpeg", PropertyCreateRules.MaximumImageSize);
        var signature = new byte[] { 0xFF, 0xD8, 0xFF };

        Assert.True(PropertyCreateRules.IsImageValid(image, signature));
    }

    [Fact]
    public void IsImageValid_RechazaFirmaInconsistente()
    {
        var image = new PropertyCreateImageMetadata("property.png", "image/png", 1_000);

        Assert.False(PropertyCreateRules.IsImageValid(image, new byte[] { 0xFF, 0xD8, 0xFF }));
    }

    [Fact]
    public void IsImageValid_RechazaTamanoSuperiorAlLimite()
    {
        var image = new PropertyCreateImageMetadata("property.jpg", "image/jpeg", PropertyCreateRules.MaximumImageSize + 1);

        Assert.False(PropertyCreateRules.IsImageValid(image, new byte[] { 0xFF, 0xD8, 0xFF }));
    }

    [Fact]
    public void Modelo_RechazaCamposObligatoriosVacios()
    {
        var model = new PropertyCreateModel();

        var results = ValidateModel(model);

        Assert.Contains(results, result => result.MemberNames.Contains(nameof(PropertyCreateModel.Title)));
        Assert.Contains(results, result => result.MemberNames.Contains(nameof(PropertyCreateModel.Description)));
        Assert.Contains(results, result => result.MemberNames.Contains(nameof(PropertyCreateModel.Address)));
        Assert.Contains(results, result => result.MemberNames.Contains(nameof(PropertyCreateModel.Status)));
    }

    [Fact]
    public void Modelo_AceptaLimitesYNumerosValidos()
    {
        var model = new PropertyCreateModel
        {
            Title = new string('t', 160),
            Description = new string('d', 1200),
            Address = new string('a', 240),
            Price = 0,
            Status = "Available",
            BedroomCount = 0,
            BathroomCount = 0,
            AreaSquareMeters = 0.0000000001m
        };

        Assert.Empty(ValidateModel(model));
    }

    [Fact]
    public void Modelo_RechazaSuperficieCeroYPrecioNegativo()
    {
        var model = new PropertyCreateModel
        {
            Title = "Casa",
            Description = "Descripcion",
            Address = "Direccion",
            Price = -1,
            Status = "Maintenance",
            BedroomCount = 0,
            BathroomCount = 0,
            AreaSquareMeters = 0
        };

        var results = ValidateModel(model);

        Assert.Contains(results, result => result.MemberNames.Contains(nameof(PropertyCreateModel.Price)));
        Assert.Contains(results, result => result.MemberNames.Contains(nameof(PropertyCreateModel.AreaSquareMeters)));
    }

    [Fact]
    public void IsImageValid_RechazaMimeIncompatible()
    {
        var image = new PropertyCreateImageMetadata("property.png", "image/jpeg", 1_000);

        Assert.False(PropertyCreateRules.IsImageValid(image, new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }));
    }

    private static List<ValidationResult> ValidateModel(PropertyCreateModel model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, true);
        return results;
    }
}
