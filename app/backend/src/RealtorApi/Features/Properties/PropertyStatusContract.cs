using System.Text.Json.Serialization;

namespace RealtorApi.Features.Properties;

[JsonConverter(typeof(JsonStringEnumConverter<PropertyStatus>))]
public enum PropertyStatus
{
    Available,
    Rented,
    Maintenance
}