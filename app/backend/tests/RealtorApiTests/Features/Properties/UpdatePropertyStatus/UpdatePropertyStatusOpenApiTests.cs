using System.Text.Json;
using RealtorApiTests.Infrastructure.OpenApi;

namespace RealtorApiTests.Features.Properties.UpdatePropertyStatus;

public sealed class UpdatePropertyStatusOpenApiTests
{
    [Fact]
    public void PublishedOperation_ContainsPatchContractAndRequiredResponses()
    {
        using var document = OpenApiDocumentReader.ReadGeneratedV1Document();
        var path = document.RootElement
            .GetProperty("paths")
            .GetProperty("/api/properties/{id}/status");

        Assert.True(path.TryGetProperty("patch", out var patch));
        Assert.True(patch.TryGetProperty("parameters", out var parameters));
        Assert.Contains(parameters.EnumerateArray(), parameter =>
            parameter.GetProperty("name").GetString() == "id");
        Assert.True(patch.TryGetProperty("requestBody", out var requestBody));
        Assert.True(requestBody.GetProperty("required").GetBoolean());
        Assert.True(patch.TryGetProperty("responses", out var responses));
        Assert.True(responses.TryGetProperty("200", out _));
        Assert.True(responses.TryGetProperty("400", out _));
        Assert.True(responses.TryGetProperty("404", out _));
    }
}
