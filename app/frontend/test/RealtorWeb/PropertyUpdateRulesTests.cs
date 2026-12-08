using System.ComponentModel.DataAnnotations;
using RealtorWeb.Features.Properties.Detail;
using RealtorWeb.Features.Properties.Update;

namespace RealtorWeb.Tests;

public sealed class PropertyUpdateRulesTests
{
    [Fact]
    public void ToFormModel_CopiaSoloLosCamposEditablesDelDetalle()
    {
        var response = CreateResponse();

        var model = PropertyUpdateRules.ToFormModel(response);

        Assert.Equal(response.Title, model.Title);
        Assert.Equal(response.Description, model.Description);
        Assert.Equal(response.Address, model.Address);
        Assert.Equal(response.Price, model.Price);
        Assert.Equal(response.Status, model.Status);
    }

    [Fact]
    public void TryParseGuid_AceptaIdentificadorValido()
    {
        Assert.True(PropertyUpdateRules.TryParseGuid(
            "d12f8d6a-2d89-4af3-b50d-0fc84dc1c501",
            out var id));
        Assert.NotEqual(Guid.Empty, id);
    }

    [Theory]
    [InlineData("")]
    [InlineData("no-es-guid")]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public void TryParseGuid_RechazaIdentificadorInvalido(string value)
    {
        Assert.False(PropertyUpdateRules.TryParseGuid(value, out _));
    }

    [Fact]
    public void ShouldAttachImage_OmiteImagenNoSeleccionada()
    {
        Assert.False(PropertyUpdateRules.ShouldAttachImage(null));
    }

    [Fact]
    public void CanReturnToDetail_RequiereActualizacionConfirmadaYOperacionVigente()
    {
        Assert.True(PropertyUpdateRules.CanReturnToDetail(updateConfirmed: true, operationIsCurrent: true));
        Assert.False(PropertyUpdateRules.CanReturnToDetail(updateConfirmed: false, operationIsCurrent: true));
        Assert.False(PropertyUpdateRules.CanReturnToDetail(updateConfirmed: true, operationIsCurrent: false));
    }

    [Fact]
    public void Modelo_RechazaCamposObligatoriosVacios()
    {
        var results = ValidateModel(new PropertyUpdateModel());

        Assert.Contains(results, result => result.MemberNames.Contains(nameof(PropertyUpdateModel.Title)));
        Assert.Contains(results, result => result.MemberNames.Contains(nameof(PropertyUpdateModel.Description)));
        Assert.Contains(results, result => result.MemberNames.Contains(nameof(PropertyUpdateModel.Address)));
        Assert.Contains(results, result => result.MemberNames.Contains(nameof(PropertyUpdateModel.Price)));
        Assert.Contains(results, result => result.MemberNames.Contains(nameof(PropertyUpdateModel.Status)));
    }

    [Fact]
    public void Modelo_AceptaLimitesInclusivosDeTextoYPrecioPositivo()
    {
        var model = ValidModel();

        Assert.Empty(ValidateModel(model));
    }

    [Theory]
    [InlineData(nameof(PropertyUpdateModel.Title), 161)]
    [InlineData(nameof(PropertyUpdateModel.Description), 1201)]
    [InlineData(nameof(PropertyUpdateModel.Address), 241)]
    public void Modelo_RechazaTextoQueExcedeLimites(string field, int length)
    {
        var model = ValidModel();
        switch (field)
        {
            case nameof(PropertyUpdateModel.Title):
                model.Title = new string('t', length);
                break;
            case nameof(PropertyUpdateModel.Description):
                model.Description = new string('d', length);
                break;
            case nameof(PropertyUpdateModel.Address):
                model.Address = new string('a', length);
                break;
        }

        Assert.Contains(ValidateModel(model), result => result.MemberNames.Contains(field));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Modelo_RechazaPrecioNoPositivo(decimal price)
    {
        var model = ValidModel();
        model.Price = price;

        Assert.Contains(ValidateModel(model), result => result.MemberNames.Contains(nameof(PropertyUpdateModel.Price)));
    }

    [Theory]
    [InlineData("Available")]
    [InlineData("Rented")]
    [InlineData("Maintenance")]
    public void IsStatusValid_AceptaEstadosPermitidos(string status)
    {
        Assert.True(PropertyUpdateRules.IsStatusValid(status));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Unavailable")]
    public void IsStatusValid_RechazaEstadosInvalidos(string? status)
    {
        Assert.False(PropertyUpdateRules.IsStatusValid(status));
    }

    [Theory]
    [InlineData("property.png", "image/png", "89504E470D0A1A0A")]
    [InlineData("property.jpg", "image/jpeg", "FFD8FF")]
    [InlineData("property.jpeg", "image/jpeg", "FFD8FF")]
    public void IsImageValid_AceptaFirmasAdmitidasEnElTamanoMaximo(
        string fileName,
        string contentType,
        string signatureHex)
    {
        var image = new PropertyUpdateImageMetadata(fileName, contentType, PropertyUpdateRules.MaximumImageSize);

        Assert.True(PropertyUpdateRules.IsImageValid(image, Convert.FromHexString(signatureHex)));
    }

    [Fact]
    public void IsImageValid_RechazaArchivoVacio()
    {
        var image = new PropertyUpdateImageMetadata("property.png", "image/png", 0);

        Assert.False(PropertyUpdateRules.IsImageValid(image, new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }));
    }

    [Fact]
    public void IsImageValid_RechazaTamanoSuperiorAlMaximo()
    {
        var image = new PropertyUpdateImageMetadata("property.jpg", "image/jpeg", PropertyUpdateRules.MaximumImageSize + 1);

        Assert.False(PropertyUpdateRules.IsImageValid(image, new byte[] { 0xFF, 0xD8, 0xFF }));
    }

    [Theory]
    [InlineData("property.png", "FFD8FF")]
    [InlineData("property.gif", "89504E470D0A1A0A")]
    public void IsImageValid_RechazaExtensionOFirmaNoAdmitida(string fileName, string signatureHex)
    {
        var image = new PropertyUpdateImageMetadata(fileName, "image/png", 100);

        Assert.False(PropertyUpdateRules.IsImageValid(image, Convert.FromHexString(signatureHex)));
    }

    [Fact]
    public void ParseValidationErrors_AsociaElErrorDelServicioYSinMutarElModelo()
    {
        var model = ValidModel();
        model.Title = "Casa de prueba";
        const string content = """{"errors":{"price":["El precio debe ser mayor que cero."],"unknown":["detalle"]}}""";

        var errors = PropertyUpdateRules.ParseValidationErrors(content);

        var error = Assert.Single(errors);
        Assert.Equal(nameof(PropertyUpdateModel.Price), error.Field);
        Assert.Equal("El precio debe ser mayor que cero.", error.Message);
        Assert.Equal(100_000m, model.Price);
        Assert.Equal("Casa de prueba", model.Title);
    }

    [Fact]
    public void ParseValidationErrors_RechazaContenidoInvalidoSinPropagarExcepcion()
    {
        Assert.Empty(PropertyUpdateRules.ParseValidationErrors("no-json"));
        Assert.Empty(PropertyUpdateRules.ParseValidationErrors(null));
    }

    [Fact]
    public void SubmissionGate_RechazaSegundoEnvioHastaCompletarElPrimero()
    {
        var gate = new PropertyUpdateSubmissionGate();

        Assert.True(gate.TryBegin(out var firstOperation));
        Assert.False(gate.TryBegin(out _));
        Assert.True(gate.IsSubmitting);

        gate.Complete(firstOperation);

        Assert.False(gate.IsSubmitting);
        Assert.True(gate.TryBegin(out _));
    }

    [Fact]
    public void SubmissionGate_LiberaLaGuardaTrasFinalizarConExitoOFallo()
    {
        var successGate = new PropertyUpdateSubmissionGate();
        Assert.True(successGate.TryBegin(out var successfulOperation));
        successGate.Complete(successfulOperation);
        Assert.False(successGate.IsSubmitting);

        var failureGate = new PropertyUpdateSubmissionGate();
        Assert.True(failureGate.TryBegin(out var failedOperation));
        failureGate.Complete(failedOperation);
        Assert.False(failureGate.IsSubmitting);
    }

    [Fact]
    public void SubmissionGate_AbandonarInvalidaLaNavegacionDeLaOperacionPendiente()
    {
        var gate = new PropertyUpdateSubmissionGate();
        Assert.True(gate.TryBegin(out var operation));

        gate.Invalidate();

        Assert.False(gate.IsSubmitting);
        Assert.False(gate.CanNavigateToDetail(operation, updateConfirmed: true));
    }

    private static PropertyUpdateModel ValidModel()
        => new()
        {
            Title = new string('t', 160),
            Description = new string('d', 1200),
            Address = new string('a', 240),
            Price = 100_000m,
            Status = "Available"
        };

    private static List<ValidationResult> ValidateModel(PropertyUpdateModel model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
        return results;
    }

    private static PropertyDetailResponse CreateResponse()
        => new(
            Guid.NewGuid(),
            "Casa prueba",
            "Descripción de prueba",
            "Calle 1",
            100_000m,
            "Available",
            3,
            2,
            150m,
            "https://example.test/property.jpg");
}
