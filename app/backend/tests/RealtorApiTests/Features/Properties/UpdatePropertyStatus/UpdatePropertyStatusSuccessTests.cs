using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using RealtorApi.Domain.Properties;
using RealtorApi.Features.Properties.UpdateStatus;
using RealtorApi.Infrastructure.Persistence;

namespace RealtorApiTests.Features.Properties.UpdatePropertyStatus;

public sealed class UpdatePropertyStatusSuccessTests
{
    [Theory]
    [InlineData("Available")]
    [InlineData("Rented")]
    [InlineData("Maintenance")]
    public async Task Success_PreservesEveryFieldExceptStatus(string status)
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        foreach (var value in Enum.GetNames<PropertyStatusValue>())
        {
            context.PropertyStatuses.Add(new PropertyStatus
            {
                Value = value,
                Description = value
            });
        }

        var property = new Property
        {
            Id = Guid.Parse("a1f0e2d4-7c81-4d12-9e61-0b7f0b1a1001"),
            Title = "Casa central",
            Description = "Descripción",
            Address = "Calle 1",
            Price = 125000m,
            Status = PropertyStatusValue.Available,
            BedroomCount = 3,
            BathroomCount = 2,
            AreaSquareMeters = 180m,
            ImageUrl = "property-image.jpg",
            CreatedAt = DateTimeOffset.Parse("2026-01-01T00:00:00+00:00"),
            UpdatedAt = DateTimeOffset.Parse("2026-01-02T00:00:00+00:00")
        };

        context.Properties.Add(property);
        await context.SaveChangesAsync();

        var originalUpdatedAt = property.UpdatedAt;
        var originalCreatedAt = property.CreatedAt;

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Scheme = "https";
        httpContext.Request.Host = new HostString("example.test");
        httpContext.Request.Body = new MemoryStream(
            Encoding.UTF8.GetBytes($"{{\"status\":\"{status}\",\"title\":\"No debe cambiar\",\"extra\":\"ignorado\"}}"));

        var handler = new UpdateStatusHandler(
            context,
            new UpdateStatusValidator(),
            NullLogger<UpdateStatusHandler>.Instance);

        var result = await handler.HandleAsync(
            property.Id,
            httpContext.Request,
            httpContext,
            CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Null(result.ValidationErrors);
        Assert.NotNull(result.Response);
        Assert.Equal(status, result.Response.Status);
        Assert.Equal(property.Title, result.Response.Title);
        Assert.Equal(property.Description, result.Response.Description);
        Assert.Equal(property.Address, result.Response.Address);
        Assert.Equal(property.Price, result.Response.Price);
        Assert.Equal(property.BedroomCount, result.Response.BedroomCount);
        Assert.Equal(property.BathroomCount, result.Response.BathroomCount);
        Assert.Equal(property.AreaSquareMeters, result.Response.AreaSquareMeters);
        Assert.Equal("https://example.test/assets/properties/property-image.jpg", result.Response.ImageUrl);
        Assert.Equal(originalCreatedAt, property.CreatedAt);
        Assert.Equal(originalUpdatedAt, property.UpdatedAt);
    }

    [Fact]
    public async Task Success_PreservesNullImageUrl()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        await using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();
        context.PropertyStatuses.Add(new PropertyStatus { Value = "Rented", Description = "Rented" });

        var property = new Property
        {
            Id = Guid.Parse("a1f0e2d4-7c81-4d12-9e61-0b7f0b1a1002"),
            Title = "Sin imagen",
            Description = "Descripción",
            Address = "Calle 2",
            Price = 80000m,
            Status = PropertyStatusValue.Available,
            ImageUrl = null
        };

        context.Properties.Add(property);
        await context.SaveChangesAsync();

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes("{\"status\":\"Rented\"}"));

        var handler = new UpdateStatusHandler(
            context,
            new UpdateStatusValidator(),
            NullLogger<UpdateStatusHandler>.Instance);

        var result = await handler.HandleAsync(property.Id, httpContext.Request, httpContext, CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Null(result.Response!.ImageUrl);
    }
}
