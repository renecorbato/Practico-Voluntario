namespace RealtorWeb.Features.Properties.Detail;

public sealed record PropertyDetailResponse(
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

public enum PropertyDetailState
{
    Loading,
    Loaded,
    NotFound,
    Error
}

public static class PropertyDetailRules
{
    public static bool TryParseGuid(string? id, out Guid guid)
        => Guid.TryParse(id, out guid) && guid != Guid.Empty;

    public static bool IsComplete(PropertyDetailResponse response, Guid requestedId)
        => response.Id == requestedId
           && !string.IsNullOrWhiteSpace(response.Title)
           && !string.IsNullOrWhiteSpace(response.Description)
           && !string.IsNullOrWhiteSpace(response.Address)
           && !string.IsNullOrWhiteSpace(response.Status);

    public static bool IsImageUnavailable(string? imageUrl)
        => string.IsNullOrWhiteSpace(imageUrl);
}
