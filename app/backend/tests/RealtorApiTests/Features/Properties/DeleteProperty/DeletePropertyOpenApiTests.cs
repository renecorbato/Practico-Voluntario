using RealtorApiTests.Infrastructure.OpenApi;

namespace RealtorApiTests.Features.Properties.DeleteProperty;

public sealed class DeletePropertyOpenApiTests
{
    [Fact]
    public void PublishedOperation_ContainsDeleteContractAndRequiredResponses()
    {
        using var document = OpenApiDocumentReader.ReadGeneratedV1Document();
        var path = document.RootElement
            .GetProperty("paths")
            .GetProperty("/api/properties/{id}");

        Assert.True(path.TryGetProperty("delete", out var deleteOperation));
        Assert.True(deleteOperation.TryGetProperty("parameters", out var parameters));
        Assert.Contains(parameters.EnumerateArray(), parameter =>
            parameter.GetProperty("name").GetString() == "id");

        Assert.True(deleteOperation.TryGetProperty("responses", out var responses));
        Assert.True(responses.TryGetProperty("204", out _));
        Assert.True(responses.TryGetProperty("400", out _));
        Assert.True(responses.TryGetProperty("404", out _));
    }
}
