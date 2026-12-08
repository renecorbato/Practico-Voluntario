using RealtorWeb.Features.Properties.Delete;

namespace RealtorWeb;

public sealed class PropertyDeleteRulesTests
{
    [Fact]
    public void Cancel_DoesNotStartAnOperation()
    {
        Assert.False(PropertyDeleteRules.CanStart(false, false));
    }

    [Fact]
    public void Confirm_StartsOneOperationOnly()
    {
        Assert.True(PropertyDeleteRules.CanStart(true, false));
        Assert.False(PropertyDeleteRules.CanStart(true, true));
    }

    [Fact]
    public void Response204_IsSuccess()
    {
        Assert.Equal(PropertyDeleteResult.Success, PropertyDeleteRules.FromStatusCode(204));
    }

    [Theory]
    [InlineData(400)]
    [InlineData(404)]
    [InlineData(500)]
    [InlineData(0)]
    public void ErrorResponses_AreNotSuccess(int statusCode)
    {
        Assert.NotEqual(PropertyDeleteResult.Success, PropertyDeleteRules.FromStatusCode(statusCode));
    }

    [Fact]
    public void ObsoleteOperation_CannotNavigateOrReportSuccess()
    {
        Assert.False(PropertyDeleteRules.CanApplyResult(true, 7, 8));
        Assert.True(PropertyDeleteRules.CanApplyResult(true, 7, 7));
    }
}
