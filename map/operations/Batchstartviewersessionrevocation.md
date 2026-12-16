<!-- Generated file — do not edit; regenerated with the SDK. -->

# Batchstartviewersessionrevocation — operations

Accessor: `client.Batchstartviewersessionrevocation` · Source: `src/AmazonInteractiveVideoService/Api/Batchstartviewersessionrevocation.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchStartViewerSessionRevocation

- **Auth**: `options.Sigv4`
- **Signature**: `BatchStartViewerSessionRevocation(BatchStartViewerSessionRevocationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchStartViewerSessionRevocationResponse`
- **Result**: `Task<ApiResult<BatchStartViewerSessionRevocationResponse, BatchStartViewerSessionRevocationApiError>> BatchStartViewerSessionRevocationAsResult(BatchStartViewerSessionRevocationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchStartViewerSessionRevocationApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchStartViewerSessionRevocationOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Batchstartviewersessionrevocation/BatchStartViewerSessionRevocationOperationRequest.cs` |
| `BatchStartViewerSessionRevocationRequest` | `src/AmazonInteractiveVideoService/Models/BatchStartViewerSessionRevocationRequest.cs` |
| `BatchStartViewerSessionRevocationResponse` | `src/AmazonInteractiveVideoService/Models/BatchStartViewerSessionRevocationResponse.cs` |
| `BatchStartViewerSessionRevocationApiError` | `src/AmazonInteractiveVideoService/Errors/BatchStartViewerSessionRevocationApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInteractiveVideoService/Models/ThrottlingException.cs` |

