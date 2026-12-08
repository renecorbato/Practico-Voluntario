using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Refit;
using RealtorWeb.Features.Properties.Detail;
using RealtorWeb.Services.Api.Properties;

namespace RealtorWeb.Features.Properties.Update;

public partial class PropertyUpdate : ComponentBase, IAsyncDisposable
{
    [Parameter]
    public string Id { get; set; } = string.Empty;

    [Inject]
    private IPropertiesApi PropertiesApi { get; set; } = default!;

    [Inject]
    private ILogger<PropertyUpdate> Logger { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    private CancellationTokenSource? cancellationTokenSource;
    private readonly PropertyUpdateSubmissionGate submissionGate = new();
    private string? loadedId;
    private long requestVersion;
    private bool isDisposed;
    private IBrowserFile? selectedImage;
    private string? imageError;
    private string? serverError;
    private ValidationMessageStore? validationMessages;

    private PropertyUpdateModel Model { get; set; } = new();
    private PropertyDetailResponse? Detail { get; set; }
    private PropertyUpdateLoadState State { get; set; } = PropertyUpdateLoadState.Loading;
    private EditContext? EditContext { get; set; }
    private bool IsSubmitting => submissionGate.IsSubmitting;
    private string? ImageError => imageError;
    private string? ServerError => serverError;

    protected override async Task OnParametersSetAsync()
    {
        if (string.Equals(Id, loadedId, StringComparison.Ordinal))
        {
            return;
        }

        loadedId = Id;
        await LoadAsync(Id);
    }

    private async Task LoadAsync(string id)
    {
        var version = ++requestVersion;
        submissionGate.Invalidate();
        Model = new PropertyUpdateModel();
        Detail = null;
        EditContext = null;
        selectedImage = null;
        imageError = null;
        serverError = null;
        State = PropertyUpdateLoadState.Loading;

        await CancelCurrentOperationAsync();
        cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;

        if (!PropertyUpdateRules.TryParseGuid(id, out var requestedId))
        {
            State = PropertyUpdateLoadState.InvalidId;
            return;
        }

        try
        {
            var response = await PropertiesApi.GetPropertyByIdAsync(id, cancellationToken);
            if (!IsCurrent(version) || cancellationToken.IsCancellationRequested)
            {
                return;
            }

            if (!PropertyDetailRules.IsComplete(response, requestedId))
            {
                State = PropertyUpdateLoadState.Error;
                return;
            }

            Detail = response;
            Model = PropertyUpdateRules.ToFormModel(response);
            EditContext = new EditContext(Model);
            validationMessages = new ValidationMessageStore(EditContext);
            State = PropertyUpdateLoadState.Ready;
        }
        catch (ApiException exception) when (exception.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            if (IsCurrent(version))
            {
                State = PropertyUpdateLoadState.NotFound;
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            Logger.LogWarning(exception, "No se pudo cargar el inmueble {PropertyId}", id);
            if (IsCurrent(version))
            {
                State = PropertyUpdateLoadState.Error;
            }
        }
    }

    private bool IsCurrent(long version)
        => !isDisposed && version == requestVersion;

    private async Task OnImageChanged(InputFileChangeEventArgs args)
    {
        imageError = null;
        selectedImage = args.FileCount == 1 ? args.File : null;

        if (selectedImage is null)
        {
            EditContext?.NotifyValidationStateChanged();
            return;
        }

        if (selectedImage.Size <= 0 || selectedImage.Size > PropertyUpdateRules.MaximumImageSize)
        {
            imageError = "Selecciona una imagen no vacía de hasta 5 MB.";
            EditContext?.NotifyValidationStateChanged();
            return;
        }

        var version = requestVersion;
        var cancellationToken = cancellationTokenSource?.Token ?? CancellationToken.None;
        try
        {
            var signature = await ReadImageSignatureAsync(selectedImage, cancellationToken);
            var metadata = ToImageMetadata(selectedImage);
            if (IsCurrent(version) && !PropertyUpdateRules.IsImageValid(metadata, signature))
            {
                imageError = "Selecciona una imagen PNG o JPG/JPEG válida.";
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            Logger.LogWarning(exception, "No se pudo leer la imagen seleccionada para {PropertyId}", Id);
            if (IsCurrent(version))
            {
                imageError = "No fue posible leer la imagen seleccionada.";
            }
        }

        EditContext?.NotifyValidationStateChanged();
    }

    private async Task HandleSubmitAsync(EditContext context)
    {
        validationMessages?.Clear();
        serverError = null;
        imageError = null;
        EditContext?.NotifyValidationStateChanged();

        if (!context.Validate())
        {
            return;
        }

        if (selectedImage is not null
            && (selectedImage.Size <= 0 || selectedImage.Size > PropertyUpdateRules.MaximumImageSize))
        {
            imageError = "Selecciona una imagen no vacía de hasta 5 MB.";
            return;
        }

        if (!submissionGate.TryBegin(out var operationId))
        {
            return;
        }

        var version = requestVersion;
        var cancellationToken = cancellationTokenSource?.Token ?? CancellationToken.None;
        MemoryStream? imageContent = null;

        try
        {
            StreamPart? imagePart = null;
            var imageMetadata = selectedImage is null ? null : ToImageMetadata(selectedImage);
            if (PropertyUpdateRules.ShouldAttachImage(imageMetadata))
            {
                var file = selectedImage!;
                await using var source = file.OpenReadStream(
                    PropertyUpdateRules.MaximumImageSize,
                    cancellationToken);
                imageContent = new MemoryStream();
                await source.CopyToAsync(imageContent, cancellationToken);
                var signature = imageContent.ToArray().Take(8).ToArray();
                if (!PropertyUpdateRules.IsImageValid(imageMetadata!, signature))
                {
                    imageError = "Selecciona una imagen PNG o JPG/JPEG válida de hasta 5 MB.";
                    return;
                }

                imageContent.Position = 0;
                imagePart = new StreamPart(imageContent, file.Name, file.ContentType);
            }

            var requestedId = Guid.Parse(Id);
            var response = await PropertiesApi.UpdatePropertyAsync(
                Id,
                Model.Title!,
                Model.Description!,
                Model.Address!,
                Model.Price!.Value,
                Model.Status!,
                imagePart,
                cancellationToken);

            if (!IsCurrent(version)
                || !submissionGate.IsCurrent(operationId)
                || cancellationToken.IsCancellationRequested)
            {
                return;
            }

            if (!PropertyUpdateRules.CanReturnToDetail(
                    updateConfirmed: response.Id == requestedId,
                    operationIsCurrent: submissionGate.IsCurrent(operationId)))
            {
                serverError = "El servicio no confirmó la actualización del inmueble solicitado.";
                return;
            }

            Navigation.NavigateTo($"/properties/{requestedId}?updated=true");
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (ApiException exception)
        {
            HandleApiException(exception);
        }
        catch (HttpRequestException exception)
        {
            Logger.LogWarning(exception, "No se pudo actualizar el inmueble {PropertyId}", Id);
            serverError = "No fue posible guardar los cambios. Verifica la conexión e intenta nuevamente.";
        }
        catch (Exception exception)
        {
            Logger.LogWarning(exception, "Ocurrió un error al actualizar el inmueble {PropertyId}", Id);
            serverError = "No fue posible guardar los cambios por un error inesperado.";
        }
        finally
        {
            imageContent?.Dispose();
            submissionGate.Complete(operationId);
            if (IsCurrent(version))
            {
                await InvokeAsync(StateHasChanged);
            }
        }
    }

    private static PropertyUpdateImageMetadata ToImageMetadata(IBrowserFile file)
        => new(file.Name, file.ContentType, file.Size);

    private static async Task<byte[]> ReadImageSignatureAsync(
        IBrowserFile file,
        CancellationToken cancellationToken)
    {
        var signature = new byte[(int)Math.Min(8, file.Size)];
        await using var stream = file.OpenReadStream(PropertyUpdateRules.MaximumImageSize, cancellationToken);
        await stream.ReadExactlyAsync(signature, cancellationToken);
        return signature;
    }

    private void HandleApiException(ApiException exception)
    {
        var statusCode = exception.StatusCode;
        if (statusCode == System.Net.HttpStatusCode.BadRequest)
        {
            var errors = PropertyUpdateRules.ParseValidationErrors(exception.Content);
            validationMessages?.Clear();
            var mappedCount = 0;

            foreach (var error in errors)
            {
                if (error.Field == "Image")
                {
                    imageError = error.Message;
                    mappedCount++;
                    continue;
                }

                var field = error.Field switch
                {
                    nameof(PropertyUpdateModel.Title) => FieldIdentifier.Create(() => Model.Title),
                    nameof(PropertyUpdateModel.Description) => FieldIdentifier.Create(() => Model.Description),
                    nameof(PropertyUpdateModel.Address) => FieldIdentifier.Create(() => Model.Address),
                    nameof(PropertyUpdateModel.Price) => FieldIdentifier.Create(() => Model.Price),
                    nameof(PropertyUpdateModel.Status) => FieldIdentifier.Create(() => Model.Status),
                    _ => (FieldIdentifier?)null
                };

                if (field.HasValue)
                {
                    validationMessages?.Add(field.Value, error.Message);
                    mappedCount++;
                }
            }

            EditContext?.NotifyValidationStateChanged();
            serverError = mappedCount > 0
                ? "Corrige los datos indicados antes de intentar nuevamente."
                : "El servicio rechazó los datos enviados. Revisa el formulario e intenta nuevamente.";
            return;
        }

        serverError = statusCode switch
        {
            System.Net.HttpStatusCode.NotFound => "El inmueble ya no está disponible para actualizar.",
            System.Net.HttpStatusCode.RequestEntityTooLarge => "La imagen supera el tamaño máximo de 5 MB.",
            System.Net.HttpStatusCode.UnsupportedMediaType => "El formato de la imagen no es compatible.",
            System.Net.HttpStatusCode.InternalServerError => "El servicio no pudo guardar los cambios. Intenta nuevamente.",
            _ => "No fue posible guardar los cambios. Revisa los datos e intenta nuevamente."
        };
    }

    private async Task CancelCurrentOperationAsync()
    {
        if (cancellationTokenSource is null)
        {
            return;
        }

        await cancellationTokenSource.CancelAsync();
        cancellationTokenSource.Dispose();
        cancellationTokenSource = null;
    }

    public async ValueTask DisposeAsync()
    {
        isDisposed = true;
        requestVersion++;
        submissionGate.Invalidate();
        await CancelCurrentOperationAsync();
    }
}
