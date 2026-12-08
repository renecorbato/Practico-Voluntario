using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using RealtorApi.Domain.Properties;
using RealtorApi.Features.Properties.UpdateStatus;
using RealtorApi.Infrastructure.Persistence;

namespace RealtorApiTests.Features.Properties.UpdatePropertyStatus;

public sealed class UpdatePropertyStatusPrecedenceTests
{
    [Fact]
    public void InvalidIdFormat_IsRejectedAsBadRequestInput()
    {
        var isValid = UpdateStatusSlice.TryParsePropertyId("not-a-uuid", out _);

        Assert.False(isValid);
    }

    [Fact]
    public async Task MissingProperty_ReturnsNotFoundBeforeReadingInvalidBody()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        await using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes("{"));

        var handler = new UpdateStatusHandler(
            context,
            new UpdateStatusValidator(),
            NullLogger<UpdateStatusHandler>.Instance);

        var result = await handler.HandleAsync(
            Guid.Parse("00000000-0000-0000-0000-000000000001"),
            httpContext.Request,
            httpContext,
            CancellationToken.None);

        Assert.True(result.NotFound);
        Assert.False(result.Succeeded);
        Assert.Null(result.ValidationErrors);
    }
}
