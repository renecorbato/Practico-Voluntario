using System.Text;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using RealtorApi.Domain.Properties;
using RealtorApi.Features.Properties.UpdateStatus;
using RealtorApi.Infrastructure.Persistence;

namespace RealtorApiTests.Features.Properties.UpdatePropertyStatus;

public sealed class UpdatePropertyStatusValidationTests
{
    [Theory]
    [InlineData("")]
    [InlineData("{")]
    [InlineData("{}")]
    [InlineData("{\"status\":null}")]
    [InlineData("{\"status\":\"\"}")]
    [InlineData("{\"status\":42}")]
    [InlineData("{\"status\":\"Archived\"}")]
    public async Task InvalidStatus_ReturnsValidationAndDoesNotPersist(string json)
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        await using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        foreach (var value in Enum.GetNames<PropertyStatusValue>())
        {
            context.PropertyStatuses.Add(new PropertyStatus { Value = value, Description = value });
        }

        var property = new Property
        {
            Id = Guid.Parse("a1f0e2d4-7c81-4d12-9e61-0b7f0b1a1003"),
            Title = "Sin cambios",
            Status = PropertyStatusValue.Maintenance,
            ImageUrl = "original.jpg"
        };
        context.Properties.Add(property);
        await context.SaveChangesAsync();

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(json));

        var handler = new UpdateStatusHandler(
            context,
            new UpdateStatusValidator(),
            NullLogger<UpdateStatusHandler>.Instance);

        var result = await handler.HandleAsync(property.Id, httpContext.Request, httpContext, CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.False(result.NotFound);
        Assert.NotNull(result.ValidationErrors);
        Assert.True(result.ValidationErrors.ContainsKey("status"));

        var persisted = await context.Properties.FindAsync(property.Id);
        Assert.Equal(PropertyStatusValue.Maintenance, persisted!.Status);
        Assert.Equal("original.jpg", persisted.ImageUrl);
    }
}
