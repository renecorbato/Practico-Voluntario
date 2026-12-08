namespace RealtorApi.Features.Properties.DeleteProperty;

public sealed record DeletePropertyQuery(string RawId) : IParsable<DeletePropertyQuery>
{
    public Guid? Id { get; init; }

    public static DeletePropertyQuery Create(string rawId)
    {
        if (!Guid.TryParseExact(rawId, "D", out var id))
        {
            return new DeletePropertyQuery(rawId);
        }

        return new DeletePropertyQuery(rawId) { Id = id };
    }

    public static DeletePropertyQuery Parse(string value, IFormatProvider? provider)
        => Create(value);

    public static bool TryParse(string? value, IFormatProvider? provider, out DeletePropertyQuery result)
    {
        result = Create(value ?? string.Empty);
        return result.Id is not null;
    }
}
