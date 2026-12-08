using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using RealtorWeb.Features.Properties.Detail;

namespace RealtorWeb.Features.Properties.Update;

public sealed class PropertyUpdateModel
{
    [Required(ErrorMessage = "Ingresa el título.")]
    [StringLength(160, ErrorMessage = "El título debe tener como máximo 160 caracteres.")]
    public string? Title { get; set; }

    [Required(ErrorMessage = "Ingresa la descripción.")]
    [StringLength(1200, ErrorMessage = "La descripción debe tener como máximo 1.200 caracteres.")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Ingresa la dirección.")]
    [StringLength(240, ErrorMessage = "La dirección debe tener como máximo 240 caracteres.")]
    public string? Address { get; set; }

    [Required(ErrorMessage = "Ingresa un precio.")]
    [PropertyUpdatePositivePrice(ErrorMessage = "El precio debe ser mayor que cero.")]
    public decimal? Price { get; set; }

    [Required(ErrorMessage = "Selecciona un estado.")]
    [RegularExpression("^(Available|Rented|Maintenance)$", ErrorMessage = "Selecciona Available, Rented o Maintenance.")]
    public string? Status { get; set; }
}

public sealed record UpdatePropertyResponse(
    Guid Id,
    string Title,
    string Status,
    string? ImageUrl);

public sealed record PropertyUpdateImageMetadata(
    string FileName,
    string ContentType,
    long Length);

public sealed record PropertyUpdateFieldError(string Field, string Message);

public sealed class PropertyUpdatePositivePriceAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
        => value is decimal price && price > 0;
}

public sealed class PropertyUpdateSubmissionGate
{
    private long operationVersion;
    private long activeOperation;

    public bool IsSubmitting { get; private set; }

    public bool TryBegin(out long operationId)
    {
        if (IsSubmitting)
        {
            operationId = activeOperation;
            return false;
        }

        IsSubmitting = true;
        activeOperation = ++operationVersion;
        operationId = activeOperation;
        return true;
    }

    public bool IsCurrent(long operationId)
        => IsSubmitting && activeOperation == operationId;

    public void Complete(long operationId)
    {
        if (IsCurrent(operationId))
        {
            IsSubmitting = false;
        }
    }

    public void Invalidate()
    {
        activeOperation = ++operationVersion;
        IsSubmitting = false;
    }

    public bool CanNavigateToDetail(long operationId, bool updateConfirmed)
        => updateConfirmed && IsCurrent(operationId);
}

public enum PropertyUpdateLoadState
{
    Loading,
    Ready,
    InvalidId,
    NotFound,
    Error
}

public static class PropertyUpdateRules
{
    public const long MaximumImageSize = 5_242_880;

    public static bool TryParseGuid(string? id, out Guid guid)
        => Guid.TryParse(id, out guid) && guid != Guid.Empty;

    public static PropertyUpdateModel ToFormModel(PropertyDetailResponse detail)
        => new()
        {
            Title = detail.Title,
            Description = detail.Description,
            Address = detail.Address,
            Price = detail.Price,
            Status = detail.Status
        };

    public static bool ShouldAttachImage(PropertyUpdateImageMetadata? image)
        => image is not null;

    public static bool CanReturnToDetail(bool updateConfirmed, bool operationIsCurrent)
        => updateConfirmed && operationIsCurrent;

    public static bool IsStatusValid(string? status)
        => status is "Available" or "Rented" or "Maintenance";

    public static bool IsImageValid(PropertyUpdateImageMetadata image, byte[] signature)
    {
        if (image.Length <= 0 || image.Length > MaximumImageSize)
        {
            return false;
        }

        var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
        var isPng = extension == ".png"
            && signature.Length >= 8
            && signature[0] == 0x89
            && signature[1] == 0x50
            && signature[2] == 0x4E
            && signature[3] == 0x47
            && signature[4] == 0x0D
            && signature[5] == 0x0A
            && signature[6] == 0x1A
            && signature[7] == 0x0A;

        var isJpeg = extension is ".jpg" or ".jpeg"
            && signature.Length >= 3
            && signature[0] == 0xFF
            && signature[1] == 0xD8
            && signature[2] == 0xFF;

        return isPng || isJpeg;
    }

    public static IReadOnlyList<PropertyUpdateFieldError> ParseValidationErrors(string? content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return [];
        }

        try
        {
            using var document = JsonDocument.Parse(content);
            var errorsElement = document.RootElement
                .EnumerateObject()
                .FirstOrDefault(property => property.Name.Equals("errors", StringComparison.OrdinalIgnoreCase))
                .Value;
            if (errorsElement.ValueKind != JsonValueKind.Object)
            {
                return [];
            }

            var result = new List<PropertyUpdateFieldError>();
            foreach (var error in errorsElement.EnumerateObject())
            {
                var field = ResolveField(error.Name);
                if (field is null)
                {
                    continue;
                }

                if (error.Value.ValueKind == JsonValueKind.Array)
                {
                    foreach (var message in error.Value.EnumerateArray())
                    {
                        result.Add(new PropertyUpdateFieldError(
                            field,
                            message.GetString() ?? "El valor no es válido."));
                    }
                }
                else if (error.Value.ValueKind == JsonValueKind.String)
                {
                    result.Add(new PropertyUpdateFieldError(
                        field,
                        error.Value.GetString() ?? "El valor no es válido."));
                }
            }

            return result;
        }
        catch (Exception exception) when (exception is JsonException or InvalidOperationException)
        {
            return [];
        }
    }

    private static string? ResolveField(string field)
        => field.TrimStart('$', '.').ToLowerInvariant() switch
        {
            "title" => nameof(PropertyUpdateModel.Title),
            "description" => nameof(PropertyUpdateModel.Description),
            "address" => nameof(PropertyUpdateModel.Address),
            "price" => nameof(PropertyUpdateModel.Price),
            "status" => nameof(PropertyUpdateModel.Status),
            "image" => "Image",
            _ => null
        };
}
