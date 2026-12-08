using System.ComponentModel.DataAnnotations;

namespace RealtorWeb.Features.Properties.Create;

public sealed class PropertyCreateModel
{
    [Required(ErrorMessage = "Ingresa el titulo.")]
    [StringLength(160, ErrorMessage = "El titulo debe tener como maximo 160 caracteres.")]
    public string? Title { get; set; }

    [Required(ErrorMessage = "Ingresa la descripcion.")]
    [StringLength(1200, ErrorMessage = "La descripcion debe tener como maximo 1.200 caracteres.")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Ingresa la direccion.")]
    [StringLength(240, ErrorMessage = "La direccion debe tener como maximo 240 caracteres.")]
    public string? Address { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "El precio debe ser mayor o igual que cero.")]
    public decimal? Price { get; set; }

    [Required(ErrorMessage = "Selecciona un estado.")]
    [RegularExpression("^(Available|Rented|Maintenance)$", ErrorMessage = "Selecciona Available, Rented o Maintenance.")]
    public string? Status { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "La cantidad de dormitorios debe ser un entero mayor o igual que cero.")]
    public int? BedroomCount { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "La cantidad de banos debe ser un entero mayor o igual que cero.")]
    public int? BathroomCount { get; set; }

    [PositiveDecimal(ErrorMessage = "La superficie debe ser mayor que cero.")]
    public decimal? AreaSquareMeters { get; set; }
}

public sealed record CreatePropertyResponse(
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

public sealed record PropertyCreateImageMetadata(
    string FileName,
    string ContentType,
    long Length);

public sealed class PositiveDecimalAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
        => value is decimal amount && amount > 0;
}

public static class PropertyCreateRules
{
    public const long MaximumImageSize = 5_242_880;

    public static bool IsStatusValid(string? status)
        => status is "Available" or "Rented" or "Maintenance";

    public static bool IsImageValid(PropertyCreateImageMetadata image, byte[] signature)
    {
        if (image.Length <= 0 || image.Length > MaximumImageSize)
        {
            return false;
        }

        var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
        var isPng = extension == ".png"
            && image.ContentType.Equals("image/png", StringComparison.OrdinalIgnoreCase)
            && signature.Length >= 8
            && signature[0] == 0x89
            && signature[1] == 0x50
            && signature[2] == 0x4E
            && signature[3] == 0x47
            && signature[4] == 0x0D
            && signature[5] == 0x0A
            && signature[6] == 0x1A
            && signature[7] == 0x0A;

        var isJpeg = (extension is ".jpg" or ".jpeg")
            && (image.ContentType.Equals("image/jpeg", StringComparison.OrdinalIgnoreCase)
                || image.ContentType.Equals("image/jpg", StringComparison.OrdinalIgnoreCase))
            && signature.Length >= 3
            && signature[0] == 0xFF
            && signature[1] == 0xD8
            && signature[2] == 0xFF;

        return isPng || isJpeg;
    }
}
