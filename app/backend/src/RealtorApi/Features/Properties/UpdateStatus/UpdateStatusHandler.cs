using System.Text.Json;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using RealtorApi.Domain.Properties;
using RealtorApi.Infrastructure.Handlers;
using RealtorApi.Infrastructure.Persistence;

namespace RealtorApi.Features.Properties.UpdateStatus;

public sealed class UpdateStatusHandler(
    AppDbContext dbContext,
    IValidator<UpdateStatusRequest> validator,
    ILogger<UpdateStatusHandler> logger) : IHandler
{
    public async Task<UpdateStatusHandlerResult> HandleAsync(
        Guid id,
        HttpRequest request,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var property = await dbContext.Properties.FindAsync(
            new object[] { id },
            cancellationToken);

        if (property is null)
        {
            logger.LogInformation(
                "Actualización de estado: propiedad no encontrada con id '{PropertyId}'.",
                id);

            return UpdateStatusHandlerResult.PropertyNotFound();
        }

        UpdateStatusRequest? updateRequest;
        try
        {
            updateRequest = await JsonSerializer.DeserializeAsync<UpdateStatusRequest>(
                request.Body,
                new JsonSerializerOptions(JsonSerializerDefaults.Web),
                cancellationToken);
        }
        catch (JsonException)
        {
            updateRequest = null;
        }

        updateRequest ??= new UpdateStatusRequest();

        var validationResult = await validator.ValidateAsync(updateRequest, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(
                    group => group.Key == "Status" ? "status" : group.Key,
                    group => group
                        .Select(error => error.ErrorMessage)
                        .Distinct(StringComparer.Ordinal)
                        .ToArray(),
                    StringComparer.Ordinal);

            return UpdateStatusHandlerResult.Validation(errors);
        }

        var status = (PropertyStatusValue)updateRequest.Status!.Value;

        var isPersistedStatus = await dbContext.PropertyStatuses
            .AnyAsync(statusRecord => statusRecord.Value == status.ToString(), cancellationToken);

        if (!isPersistedStatus)
        {
            return UpdateStatusHandlerResult.Validation(
                new Dictionary<string, string[]>
                {
                    ["status"] = ["status debe ser uno de los valores permitidos."]
                });
        }

        property.Status = status;

        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Estado de propiedad '{PropertyId}' actualizado correctamente.",
            id);

        return UpdateStatusHandlerResult.Success(property.ToResponse(httpContext));
    }
}

public sealed record UpdateStatusHandlerResult(
    bool Succeeded,
    bool NotFound,
    IReadOnlyDictionary<string, string[]>? ValidationErrors,
    UpdateStatusResponse? Response)
{
    public static UpdateStatusHandlerResult Success(UpdateStatusResponse response)
        => new(true, false, null, response);

    public static UpdateStatusHandlerResult PropertyNotFound()
        => new(false, true, null, null);

    public static UpdateStatusHandlerResult Validation(IReadOnlyDictionary<string, string[]> errors)
        => new(false, false, errors, null);
}