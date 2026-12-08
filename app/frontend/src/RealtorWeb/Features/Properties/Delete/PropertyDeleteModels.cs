namespace RealtorWeb.Features.Properties.Delete;

public enum PropertyDeleteResult
{
    Success,
    InvalidRequest,
    NotFound,
    Error
}

public enum PropertyDeleteState
{
    Idle,
    Confirming,
    InProgress,
    Success,
    Error
}

public static class PropertyDeleteRules
{
    public static bool CanStart(bool confirmed, bool operationInProgress)
        => confirmed && !operationInProgress;

    public static PropertyDeleteResult FromStatusCode(int statusCode)
        => statusCode switch
        {
            204 => PropertyDeleteResult.Success,
            400 => PropertyDeleteResult.InvalidRequest,
            404 => PropertyDeleteResult.NotFound,
            _ => PropertyDeleteResult.Error
        };

    public static bool CanApplyResult(bool operationIsCurrent, long operationId, long currentId)
        => operationIsCurrent && operationId == currentId;
}
