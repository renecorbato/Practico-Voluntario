using RealtorWeb.Features.Properties.Delete;
using RealtorWeb.Features.Properties.Detail;

namespace RealtorWeb;

public class PropertyDetailRulesTests
{
    [Fact]
    public void TryParseGuid_AceptaGuidValido()
    {
        var result = PropertyDetailRules.TryParseGuid(
            "d12f8d6a-2d89-4af3-b50d-0fc84dc1c501",
            out var guid);

        Assert.True(result);
        Assert.NotEqual(Guid.Empty, guid);
    }

    [Theory]
    [InlineData("")]
    [InlineData("no-es-guid")]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public void TryParseGuid_RechazaIdInvalido(string id)
    {
        Assert.False(PropertyDetailRules.TryParseGuid(id, out _));
    }

    [Fact]
    public void IsComplete_RechazaRespuestaDeOtroId()
    {
        var requestedId = Guid.NewGuid();
        var response = CreateResponse(Guid.NewGuid());

        Assert.False(PropertyDetailRules.IsComplete(response, requestedId));
    }

    [Fact]
    public void IsComplete_AceptaContratoCompleto()
    {
        var requestedId = Guid.NewGuid();
        var response = CreateResponse(requestedId);

        Assert.True(PropertyDetailRules.IsComplete(response, requestedId));
    }

    [Fact]
    public void ObsoleteDeleteOperation_DoesNotApplySuccess()
    {
        Assert.False(PropertyDeleteRules.CanApplyResult(true, 9, 10));
        Assert.True(PropertyDeleteRules.CanApplyResult(true, 9, 9));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void IsImageUnavailable_AceptaAusenciaDeUrl(string? imageUrl)
    {
        Assert.True(PropertyDetailRules.IsImageUnavailable(imageUrl));
    }

    [Fact]
    public void IsImageUnavailable_AceptaUrlPresente()
    {
        Assert.False(PropertyDetailRules.IsImageUnavailable("https://example.test/property.jpg"));
    }

    private static PropertyDetailResponse CreateResponse(Guid id)
    {
        return new PropertyDetailResponse(
            id,
            "Casa prueba",
            "Descripcion",
            "Calle 1",
            100000m,
            "Available",
            3,
            2,
            150m,
            null);
    }
}
