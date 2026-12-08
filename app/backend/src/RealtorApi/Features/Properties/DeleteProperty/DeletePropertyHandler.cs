using RealtorApi.Infrastructure.Handlers;
using RealtorApi.Infrastructure.Persistence;

namespace RealtorApi.Features.Properties.DeleteProperty;

public sealed class DeletePropertyHandler(
    AppDbContext dbContext,
    ILogger<DeletePropertyHandler> logger) : IHandler
{
    public async Task<DeletePropertyHandlerResult> HandleAsync(
        DeletePropertyQuery query,
        CancellationToken cancellationToken)
    {
        if (query.Id is null)
        {
            throw new InvalidOperationException("DeletePropertyHandler recibió un id no parseado.");
        }

        var property = await dbContext.Properties.FindAsync(
            new object[] { query.Id.Value },
            cancellationToken);

        if (property is null)
        {
            logger.LogInformation(
                "Eliminación de propiedad: no encontrada. PropertyId={PropertyId}",
                query.Id.Value);

            return DeletePropertyHandlerResult.PropertyNotFound();
        }

        dbContext.Properties.Remove(property);
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Propiedad eliminada correctamente. PropertyId={PropertyId}",
            query.Id.Value);

        return DeletePropertyHandlerResult.Success();
    }
}

public sealed record DeletePropertyHandlerResult(bool Succeeded, bool NotFound)
{
    public static DeletePropertyHandlerResult Success()
        => new(true, false);

    public static DeletePropertyHandlerResult PropertyNotFound()
        => new(false, true);
}
