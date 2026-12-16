<!-- Generated file — do not edit; regenerated with the SDK. -->

# Listchannels — operations

Accessor: `client.Listchannels` · Source: `src/AmazonInteractiveVideoService/Api/Listchannels.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListChannels

- **Auth**: `options.Sigv4`
- **Signature**: `ListChannels(ListChannelsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListChannelsResponse`
- **Result**: `Task<ApiResult<ListChannelsResponse, ListChannelsError>> ListChannelsAsResult(ListChannelsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListChannelsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListChannelsOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Listchannels/ListChannelsOperationRequest.cs` |
| `ListChannelsRequest` | `src/AmazonInteractiveVideoService/Models/ListChannelsRequest.cs` |
| `ListChannelsResponse` | `src/AmazonInteractiveVideoService/Models/ListChannelsResponse.cs` |
| `ListChannelsError` | `src/AmazonInteractiveVideoService/Errors/ListChannelsError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonInteractiveVideoService/Models/ConflictException.cs` |

