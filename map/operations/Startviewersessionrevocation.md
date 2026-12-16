<!-- Generated file — do not edit; regenerated with the SDK. -->

# Startviewersessionrevocation — operations

Accessor: `client.Startviewersessionrevocation` · Source: `src/AmazonInteractiveVideoService/Api/Startviewersessionrevocation.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### StartViewerSessionRevocation

- **Auth**: `options.Sigv4`
- **Signature**: `StartViewerSessionRevocation(StartViewerSessionRevocationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StartViewerSessionRevocationError>> StartViewerSessionRevocationAsResult(StartViewerSessionRevocationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartViewerSessionRevocationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartViewerSessionRevocationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Startviewersessionrevocation/StartViewerSessionRevocationOperationRequest.cs` |
| `StartViewerSessionRevocationRequest` | `src/AmazonInteractiveVideoService/Models/StartViewerSessionRevocationRequest.cs` |
| `StartViewerSessionRevocationError` | `src/AmazonInteractiveVideoService/Errors/StartViewerSessionRevocationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInteractiveVideoService/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInteractiveVideoService/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

