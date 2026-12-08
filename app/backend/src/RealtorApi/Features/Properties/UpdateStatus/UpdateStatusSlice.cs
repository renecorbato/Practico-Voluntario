using Microsoft.AspNetCore.Mvc;
using RealtorApi.Infrastructure.Slices;

namespace RealtorApi.Features.Properties.UpdateStatus;

public sealed class UpdateStatusSlice : ISlice
{
    public static bool TryParsePropertyId(string id, out Guid propertyId)
        => Guid.TryParse(id, out propertyId);

    public void AddEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPatch("/api/properties/{id}/status", HandleAsync)
            .WithName("UpdatePropertyStatus")
            .WithSummary("Actualizar únicamente el estado de una propiedad")
            .WithDescription("Modifica status sin alterar los demás datos de la propiedad.")
            .Accepts<UpdateStatusRequest>("application/json")
            .Produces<UpdateStatusResponse>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> HandleAsync(
        string id,
        HttpRequest request,
        UpdateStatusHandler handler,
        ILogger<UpdateStatusSlice> logger,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        if (!TryParsePropertyId(id, out var propertyId))
        {
            logger.LogWarning(
                "Solicitud de actualización de estado con id inválido. RawId={RawId}",
                id);

            var invalidIdDetails = new ValidationProblemDetails(
                new Dictionary<string, string[]>(StringComparer.Ordinal)
                {
                    ["id"] = ["id debe ser un GUID válido."]
                })
            {
                Status = StatusCodes.Status400BadRequest
            };

            return TypedResults.BadRequest(invalidIdDetails);
        }

        var result = await handler.HandleAsync(
            propertyId,
            request,
            httpContext,
            cancellationToken);

        if (result.NotFound)
        {
            return TypedResults.Problem(
                title: "Propiedad no encontrada.",
                detail: "No existe una propiedad con el id proporcionado.",
                statusCode: StatusCodes.Status404NotFound);
        }

        if (result.ValidationErrors is not null)
        {
            var details = new ValidationProblemDetails(
                result.ValidationErrors.ToDictionary(
                    pair => pair.Key,
                    pair => pair.Value,
                    StringComparer.Ordinal))
            {
                Status = StatusCodes.Status400BadRequest
            };

            return TypedResults.BadRequest(details);
        }

        return TypedResults.Ok(result.Response!);
    }
}
