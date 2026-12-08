using RealtorApi.Features.Properties.DeleteProperty;

namespace RealtorApiTests.Features.Properties.DeleteProperty;

public sealed class DeletePropertyValidatorTests
{
    [Fact]
    public async Task ValidCanonicalGuid_PassesValidation()
    {
        var query = DeletePropertyQuery.Create("d12f8d6a-2d89-4af3-b50d-0fc84dc1c501");
        var validator = new DeletePropertyValidator();

        var result = await validator.ValidateAsync(query);

        Assert.True(result.IsValid);
        Assert.NotNull(query.Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData("no-es-guid")]
    public async Task InvalidGuid_FailsValidation(string rawId)
    {
        var query = DeletePropertyQuery.Create(rawId);
        var validator = new DeletePropertyValidator();

        var result = await validator.ValidateAsync(query);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == "Id");
    }
}
