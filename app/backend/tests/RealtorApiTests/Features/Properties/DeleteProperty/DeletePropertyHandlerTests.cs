using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using RealtorApi.Domain.Properties;
using RealtorApi.Features.Properties.DeleteProperty;
using RealtorApi.Infrastructure.Persistence;

namespace RealtorApiTests.Features.Properties.DeleteProperty;

public sealed class DeletePropertyHandlerTests
{
    [Fact]
    public async Task ExistingProperty_IsRemovedAndOtherPropertyIsPreserved()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;

        await using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var removedId = Guid.Parse("d12f8d6a-2d89-4af3-b50d-0fc84dc1c501");
        var preservedId = Guid.Parse("d12f8d6a-2d89-4af3-b50d-0fc84dc1c502");
        context.Properties.AddRange(
            new Property
            {
                Id = removedId,
                Title = "Removida",
                Description = "Descripción",
                Address = "Calle uno",
                Price = 100m,
                Status = PropertyStatusValue.Available,
                ImageUrl = "https://example.test/property.jpg"
            },
            new Property
            {
                Id = preservedId,
                Title = "Conservada",
                Description = "Descripción",
                Address = "Calle dos",
                Price = 200m,
                Status = PropertyStatusValue.Rented
            });
        await context.SaveChangesAsync();

        var handler = new DeletePropertyHandler(context, NullLogger<DeletePropertyHandler>.Instance);
        var result = await handler.HandleAsync(
            DeletePropertyQuery.Create(removedId.ToString("D")),
            CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.False(result.NotFound);
        Assert.Null(await context.Properties.FindAsync(removedId));
        Assert.NotNull(await context.Properties.FindAsync(preservedId));
    }

    [Fact]
    public async Task RepeatedDeletion_ReturnsNotFoundWithoutChanges()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;

        await using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var propertyId = Guid.Parse("d12f8d6a-2d89-4af3-b50d-0fc84dc1c505");
        context.Properties.Add(new Property
        {
            Id = propertyId,
            Title = "Repetida",
            Description = "Descripción",
            Address = "Calle cuatro",
            Price = 400m,
            Status = PropertyStatusValue.Available
        });
        await context.SaveChangesAsync();

        var handler = new DeletePropertyHandler(context, NullLogger<DeletePropertyHandler>.Instance);
        var query = DeletePropertyQuery.Create(propertyId.ToString("D"));

        var first = await handler.HandleAsync(query, CancellationToken.None);
        var second = await handler.HandleAsync(query, CancellationToken.None);

        Assert.True(first.Succeeded);
        Assert.False(second.Succeeded);
        Assert.True(second.NotFound);
        Assert.Null(await context.Properties.FindAsync(propertyId));
    }

    [Fact]
    public async Task MissingProperty_ReturnsNotFoundWithoutChanges()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;

        await using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var existingId = Guid.Parse("d12f8d6a-2d89-4af3-b50d-0fc84dc1c503");
        context.Properties.Add(new Property
        {
            Id = existingId,
            Title = "Existente",
            Description = "Descripción",
            Address = "Calle tres",
            Price = 300m,
            Status = PropertyStatusValue.Maintenance
        });
        await context.SaveChangesAsync();

        var missingId = Guid.Parse("d12f8d6a-2d89-4af3-b50d-0fc84dc1c504");
        var handler = new DeletePropertyHandler(context, NullLogger<DeletePropertyHandler>.Instance);
        var result = await handler.HandleAsync(
            DeletePropertyQuery.Create(missingId.ToString("D")),
            CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.True(result.NotFound);
        Assert.NotNull(await context.Properties.FindAsync(existingId));
    }
}
