using System.Text.Json;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Refit;
using RealtorWeb.Services.Api.Properties;

namespace RealtorWeb.Features.Properties.Create;

public partial class PropertyCreate : ComponentBase
{
    [Inject] private IPropertiesApi PropertiesApi { get; set; } = default!;
    [Inject] private NavigationManager Navigation { get; set; } = default!;

    private PropertyCreateModel Model { get; } = new()
    {
        Status = "Available"
    };

    private EditContext? editContext;
    private ValidationMessageStore? validationMessages;
    private IBrowserFile? selectedImage;
    private string? imageError;
    private string? serverError;
    private bool isSubmitting;

    protected override void OnInitialized()
    {
        editContext = new EditContext(Model);
        validationMessages = new ValidationMessageStore(editContext);
    }

    private async Task OnImageChanged(InputFileChangeEventArgs args)
    {
        imageError = null;
        validationMessages?.Clear();
        selectedImage = args.FileCount == 1 ? args.File : null;

        if (selectedImage is null)
        {
            editContext?.NotifyValidationStateChanged();
            return;
        }

        try
        {
            await using var stream = selectedImage.OpenReadStream(PropertyCreateRules.MaximumImageSize);
            var signature = new byte[Math.Min(8, stream.CanSeek ? stream.Length : 8)];
            var read = await stream.ReadAsync(signature.AsMemory(0, signature.Length));
            var metadata = new PropertyCreateImageMetadata(
                selectedImage.Name,
                selectedImage.ContentType,
                selectedImage.Size);

            if (read != signature.Length || !PropertyCreateRules.IsImageValid(metadata, signature))
            {
                imageError = "Selecciona una imagen PNG o JPG/JPEG valida y menor o igual a 5 MB.";
                selectedImage = null;
            }
        }
        catch (Exception)
        {
            imageError = "No fue posible leer la imagen seleccionada.";
            selectedImage = null;
        }

        editContext?.NotifyValidationStateChanged();
    }

    private async Task HandleValidSubmit()
    {
        if (isSubmitting)
        {
            return;
        }

        validationMessages?.Clear();
        serverError = null;

        if (selectedImage is not null)
        {
            try
            {
                await using var source = selectedImage.OpenReadStream(PropertyCreateRules.MaximumImageSize);
                using var memory = new MemoryStream();
                await source.CopyToAsync(memory);

                var signature = memory.ToArray().Take(8).ToArray();
                var metadata = new PropertyCreateImageMetadata(selectedImage.Name, selectedImage.ContentType, selectedImage.Size);
                if (!PropertyCreateRules.IsImageValid(metadata, signature))
                {
                    imageError = "Selecciona una imagen PNG o JPG/JPEG valida y menor o igual a 5 MB.";
                    editContext?.NotifyValidationStateChanged();
                    return;
                }
            }
            catch (Exception)
            {
                imageError = "No fue posible leer la imagen seleccionada.";
                editContext?.NotifyValidationStateChanged();
                return;
            }
        }

        isSubmitting = true;

        try
        {
            StreamPart? imagePart = null;
            MemoryStream? imageMemory = null;

            if (selectedImage is not null)
            {
                await using var source = selectedImage.OpenReadStream(PropertyCreateRules.MaximumImageSize);
                imageMemory = new MemoryStream();
                await source.CopyToAsync(imageMemory);
                imageMemory.Position = 0;
                imagePart = new StreamPart(imageMemory, selectedImage.Name, selectedImage.ContentType);
            }

            await PropertiesApi.CreatePropertyAsync(
                Model.Title!,
                Model.Description!,
                Model.Address!,
                Model.Price!.Value,
                Model.Status!,
                Model.BedroomCount!.Value,
                Model.BathroomCount!.Value,
                Model.AreaSquareMeters!.Value,
                imagePart,
                CancellationToken.None);

            imageMemory?.Dispose();
            Navigation.NavigateTo("/?created=true");
        }
        catch (ApiException exception)
        {
            await HandleApiExceptionAsync(exception);
        }
        catch (HttpRequestException)
        {
            serverError = "No fue posible completar el alta. Verifica la conexion e intenta nuevamente.";
        }
        catch (Exception)
        {
            serverError = "No fue posible completar el alta por un error inesperado.";
        }
        finally
        {
            isSubmitting = false;
            await InvokeAsync(StateHasChanged);
        }
    }

    private Task HandleApiExceptionAsync(ApiException exception)
    {
        if (exception.StatusCode == System.Net.HttpStatusCode.BadRequest)
        {
            ApplyValidationProblem(exception.Content);
            if (serverError is null)
            {
                serverError = "Corrige los datos indicados antes de intentar nuevamente.";
            }
        }
        else if (exception.StatusCode == System.Net.HttpStatusCode.RequestEntityTooLarge)
        {
            serverError = "La imagen supera el tamano admitido de 5 MB.";
        }
        else if (exception.StatusCode == System.Net.HttpStatusCode.UnsupportedMediaType)
        {
            serverError = "El formato de la imagen no es compatible.";
        }
        else if (exception.StatusCode == System.Net.HttpStatusCode.InternalServerError)
        {
            serverError = "El servicio no pudo completar el alta. Intenta nuevamente.";
        }
        else
        {
            serverError = "No fue posible completar el alta. Intenta nuevamente.";
        }

        return Task.CompletedTask;
    }

    private void ApplyValidationProblem(string? content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return;
        }

        try
        {
            using var document = JsonDocument.Parse(content);
            if (!document.RootElement.TryGetProperty("errors", out var errors))
            {
                return;
            }

            foreach (var error in errors.EnumerateObject())
            {
                var resolvedField = ResolveField(error.Name);
                if (!resolvedField.HasValue)
                {
                    continue;
                }

                var field = resolvedField.Value;
                validationMessages?.Clear(field);
                foreach (var message in error.Value.EnumerateArray())
                {
                    validationMessages?.Add(field, message.GetString() ?? "El valor no es valido.");
                }
            }

            editContext?.NotifyValidationStateChanged();
        }
        catch (JsonException)
        {
            serverError = "El servicio rechazo los datos enviados.";
        }
    }

    private FieldIdentifier? ResolveField(string name)
    {
        var propertyName = name.TrimStart('$', '.') switch
        {
            var value when value.Equals("title", StringComparison.OrdinalIgnoreCase) => nameof(PropertyCreateModel.Title),
            var value when value.Equals("description", StringComparison.OrdinalIgnoreCase) => nameof(PropertyCreateModel.Description),
            var value when value.Equals("address", StringComparison.OrdinalIgnoreCase) => nameof(PropertyCreateModel.Address),
            var value when value.Equals("price", StringComparison.OrdinalIgnoreCase) => nameof(PropertyCreateModel.Price),
            var value when value.Equals("status", StringComparison.OrdinalIgnoreCase) => nameof(PropertyCreateModel.Status),
            var value when value.Equals("bedroomCount", StringComparison.OrdinalIgnoreCase) => nameof(PropertyCreateModel.BedroomCount),
            var value when value.Equals("bathroomCount", StringComparison.OrdinalIgnoreCase) => nameof(PropertyCreateModel.BathroomCount),
            var value when value.Equals("areaSquareMeters", StringComparison.OrdinalIgnoreCase) => nameof(PropertyCreateModel.AreaSquareMeters),
            _ => null
        };

        if (propertyName is null)
        {
            return null;
        }

        var property = typeof(PropertyCreateModel).GetProperty(propertyName);
        return property is null ? null : new FieldIdentifier(Model, propertyName);
    }

    private void Cancel() => Navigation.NavigateTo("/");
}
