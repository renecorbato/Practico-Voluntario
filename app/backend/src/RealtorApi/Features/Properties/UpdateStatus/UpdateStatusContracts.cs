using RealtorApi.Features.Properties;
using RealtorApi.Features.Properties.GetPropertyById;

namespace RealtorApi.Features.Properties.UpdateStatus;

public sealed class UpdateStatusRequest
{
    public PropertyStatus? Status { get; set; }
}

public sealed record UpdateStatusResponse(
    Guid Id,
    string Title,
    string Description,
    string Address,
    decimal Price,
    string Status,
    int BedroomCount,
    int BathroomCount,
    decimal AreaSquareMeters,
    string? ImageUrl);