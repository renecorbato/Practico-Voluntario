using Microsoft.AspNetCore.Mvc;
using RealtorApi.Infrastructure.Slices;

namespace RealtorApi.Features.Properties.DeleteProperty;

public sealed class DeletePropertySlice : ISlice
{
    public void AddEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/properties/{id}", HandleAsync)
            .WithName("DeleteProperty")
            .WithSummary("Eliminar una propiedad")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> HandleAsync(
        [FromRoute(Name = "id")] DeletePropertyQuery query,
        DeletePropertyHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(query, cancellationToken);

        if (result.NotFound)
        {
            return TypedResults.Problem(
                title: "Propiedad no encontrada.",
                detail: "No existe una propiedad con el id proporcionado.",
                statusCode: StatusCodes.Status404NotFound);
        }

        return TypedResults.NoContent();
    }
}
