using Microsoft.AspNetCore.Components;
using Refit;
using RealtorWeb.Features.Properties.Delete;
using RealtorWeb.Services.Api.Properties;

namespace RealtorWeb.Features.Properties.Detail;

public partial class PropertyDetailView : ComponentBase, IAsyncDisposable
{
    private CancellationTokenSource? cancellationTokenSource;
    private CancellationTokenSource? deleteCancellationTokenSource;
    private long requestVersion;
    private long deleteRequestVersion;
    private bool deleteConfirmationOpen;
    private bool deleteInProgress;
    private string? deleteErrorMessage;

    [Parameter]
    public string Id { get; set; } = string.Empty;

    [Parameter]
    public bool Updated { get; set; }

    [Inject]
    private IPropertiesApi PropertiesApi { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    private PropertyDetailResponse? Response { get; set; }
    private PropertyDetailState State { get; set; } = PropertyDetailState.Loading;
    private bool ImageUnavailable { get; set; }

    protected override async Task OnParametersSetAsync()
    {
        await LoadAsync(Id);
    }

    private async Task LoadAsync(string id)
    {
        requestVersion++;
        var version = requestVersion;

        if (cancellationTokenSource is not null)
        {
            await cancellationTokenSource.CancelAsync();
            cancellationTokenSource.Dispose();
        }

        cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;

        Response = null;
        ImageUnavailable = true;
        State = PropertyDetailState.Loading;

        if (!PropertyDetailRules.TryParseGuid(id, out var requestedId))
        {
            State = PropertyDetailState.Error;
            return;
        }

        try
        {
            var response = await PropertiesApi.GetPropertyByIdAsync(id, cancellationToken);

            if (version != requestVersion)
            {
                return;
            }

            if (!PropertyDetailRules.IsComplete(response, requestedId))
            {
                State = PropertyDetailState.Error;
                return;
            }

            Response = response;
            ImageUnavailable = PropertyDetailRules.IsImageUnavailable(response.ImageUrl);
            State = PropertyDetailState.Loaded;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (ApiException exception) when (exception.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            if (version == requestVersion)
            {
                State = PropertyDetailState.NotFound;
            }
        }
        catch (Exception)
        {
            if (version == requestVersion)
            {
                State = PropertyDetailState.Error;
            }
        }
    }

    private void OpenDelete()
    {
        deleteConfirmationOpen = true;
        deleteErrorMessage = null;
    }

    private void CancelDelete()
    {
        if (deleteInProgress)
        {
            return;
        }

        deleteConfirmationOpen = false;
        deleteErrorMessage = null;
    }

    private async Task ConfirmDeleteAsync()
    {
        if (Response is null || !PropertyDeleteRules.CanStart(true, deleteInProgress))
        {
            return;
        }

        deleteInProgress = true;
        deleteErrorMessage = null;
        deleteRequestVersion++;
        var operationId = deleteRequestVersion;

        if (deleteCancellationTokenSource is not null)
        {
            await deleteCancellationTokenSource.CancelAsync();
            deleteCancellationTokenSource.Dispose();
        }

        deleteCancellationTokenSource = new CancellationTokenSource();

        try
        {
            await PropertiesApi.DeletePropertyAsync(Id, deleteCancellationTokenSource.Token);

            if (!PropertyDeleteRules.CanApplyResult(true, operationId, deleteRequestVersion))
            {
                return;
            }

            deleteInProgress = false;
            deleteConfirmationOpen = false;
            Navigation.NavigateTo("/?deleted=true");
        }
        catch (OperationCanceledException)
        {
            if (PropertyDeleteRules.CanApplyResult(true, operationId, deleteRequestVersion))
            {
                deleteInProgress = false;
                deleteErrorMessage = "La eliminación fue cancelada. La propiedad permanece visible.";
                StateHasChanged();
            }
        }
        catch (ApiException exception)
        {
            if (!PropertyDeleteRules.CanApplyResult(true, operationId, deleteRequestVersion))
            {
                return;
            }

            deleteInProgress = false;
            deleteErrorMessage = PropertyDeleteRules.FromStatusCode((int)exception.StatusCode) switch
            {
                PropertyDeleteResult.InvalidRequest => "El identificador de la propiedad no es válido.",
                PropertyDeleteResult.NotFound => "La propiedad ya no existe.",
                _ => "No fue posible eliminar la propiedad. Intenta nuevamente."
            };
            StateHasChanged();
        }
        catch (Exception)
        {
            if (PropertyDeleteRules.CanApplyResult(true, operationId, deleteRequestVersion))
            {
                deleteInProgress = false;
                deleteErrorMessage = "No fue posible eliminar la propiedad. Verifica la conexión e intenta nuevamente.";
                StateHasChanged();
            }
        }
    }

    private void HandleImageError()
    {
        ImageUnavailable = true;
    }

    public async ValueTask DisposeAsync()
    {
        deleteRequestVersion++;

        if (deleteCancellationTokenSource is not null)
        {
            await deleteCancellationTokenSource.CancelAsync();
            deleteCancellationTokenSource.Dispose();
        }

        if (cancellationTokenSource is not null)
        {
            await cancellationTokenSource.CancelAsync();
            cancellationTokenSource.Dispose();
        }
    }
}
