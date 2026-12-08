using Microsoft.AspNetCore.Components;
using Refit;
using RealtorWeb.Features.Properties.Delete;
using RealtorWeb.Services.Api.Properties;

namespace RealtorWeb.Features.Properties.List;

public enum PropertyListStateType
{
    Loading,
    Empty,
    Error
}

public partial class PropertyList : ComponentBase, IAsyncDisposable
{
    private const int DefaultPageSize = 9;

    private CancellationTokenSource? cancellationTokenSource;
    private CancellationTokenSource? deleteCancellationTokenSource;
    private PagedPropertyListResponse? response;
    private string? errorMessage;
    private bool isLoading = true;
    private int currentPage = 1;
    private long requestVersion;
    private long deleteRequestVersion;
    private PropertyListItem? deleteCandidate;
    private bool deleteInProgress;
    private string? deleteErrorMessage;

    [Inject] private IPropertiesApi PropertiesApi { get; set; } = default!;

    [SupplyParameterFromQuery(Name = "created")]
    public bool Created { get; set; }

    [SupplyParameterFromQuery(Name = "deleted")]
    public bool Deleted { get; set; }
    protected override async Task OnInitializedAsync()
    {
        await LoadPageAsync(currentPage);
    }

    private bool CanGoNext => response?.HasNext == true;

    private bool CanGoPrevious => response?.HasPrevious == true;

    private async Task LoadPageAsync(int page)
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

        isLoading = true;
        errorMessage = null;
        StateHasChanged();

        try
        {
            var pageResponse = await PropertiesApi.GetPropertiesAsync(page, DefaultPageSize, cancellationToken);

            if (version != requestVersion)
            {
                return;
            }

            response = pageResponse;
            currentPage = pageResponse.Page;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return;
        }
        catch (Exception)
        {
            if (version != requestVersion)
            {
                return;
            }

            response = null;
            errorMessage = "No fue posible recuperar las propiedades. Intenta nuevamente.";
        }
        finally
        {
            if (version == requestVersion)
            {
                isLoading = false;
                StateHasChanged();
            }
        }
    }

    private Task RequestDeleteAsync(PropertyListItem property)
    {
        deleteCandidate = property;
        deleteErrorMessage = null;
        StateHasChanged();
        return Task.CompletedTask;
    }

    private void CancelDelete()
    {
        if (deleteInProgress)
        {
            return;
        }

        deleteCandidate = null;
        deleteErrorMessage = null;
        StateHasChanged();
    }

    private async Task ConfirmDeleteAsync()
    {
        if (deleteCandidate is null || !PropertyDeleteRules.CanStart(true, deleteInProgress))
        {
            return;
        }

        deleteInProgress = true;
        deleteErrorMessage = null;
        deleteRequestVersion++;
        var operationId = deleteRequestVersion;
        var property = deleteCandidate;

        if (deleteCancellationTokenSource is not null)
        {
            await deleteCancellationTokenSource.CancelAsync();
            deleteCancellationTokenSource.Dispose();
        }

        deleteCancellationTokenSource = new CancellationTokenSource();
        StateHasChanged();

        try
        {
            await PropertiesApi.DeletePropertyAsync(property.Id.ToString("D"), deleteCancellationTokenSource.Token);

            if (!PropertyDeleteRules.CanApplyResult(true, operationId, deleteRequestVersion))
            {
                return;
            }

            deleteCandidate = null;
            deleteInProgress = false;
            Deleted = true;

            if (response is not null)
            {
                var remainingItems = response.Items
                    .Where(item => item.Id != property.Id)
                    .ToArray();
                var remainingCount = Math.Max(0, response.TotalItems - 1);
                response = new PagedPropertyListResponse(
                    remainingItems,
                    response.Page,
                    response.PageSize,
                    remainingCount,
                    Math.Max(1, (int)Math.Ceiling(remainingCount / (double)response.PageSize)),
                    response.Page < (int)Math.Ceiling(remainingCount / (double)response.PageSize),
                    response.Page > 1);
            }

            StateHasChanged();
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

    private Task ReloadAsync() => LoadPageAsync(currentPage);

    private Task NextAsync()
    {
        if (!CanGoNext)
        {
            return Task.CompletedTask;
        }

        return LoadPageAsync(currentPage + 1);
    }

    private Task PreviousAsync()
    {
        if (!CanGoPrevious)
        {
            return Task.CompletedTask;
        }

        return LoadPageAsync(currentPage - 1);
    }

    public async ValueTask DisposeAsync()
    {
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
