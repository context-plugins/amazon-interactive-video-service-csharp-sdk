<!-- Generated file — do not edit; regenerated with the SDK. -->

# Listrecordingconfigurations — operations

Accessor: `client.Listrecordingconfigurations` · Source: `src/AmazonInteractiveVideoService/Api/Listrecordingconfigurations.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListRecordingConfigurations

- **Auth**: `options.Sigv4`
- **Signature**: `ListRecordingConfigurations(ListRecordingConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListRecordingConfigurationsResponse`
- **Result**: `Task<ApiResult<ListRecordingConfigurationsResponse, ListRecordingConfigurationsError>> ListRecordingConfigurationsAsResult(ListRecordingConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRecordingConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRecordingConfigurationsOperationRequest` | `src/AmazonInteractiveVideoService/Requests/Listrecordingconfigurations/ListRecordingConfigurationsOperationRequest.cs` |
| `ListRecordingConfigurationsRequest` | `src/AmazonInteractiveVideoService/Models/ListRecordingConfigurationsRequest.cs` |
| `ListRecordingConfigurationsResponse` | `src/AmazonInteractiveVideoService/Models/ListRecordingConfigurationsResponse.cs` |
| `ListRecordingConfigurationsError` | `src/AmazonInteractiveVideoService/Errors/ListRecordingConfigurationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonInteractiveVideoService/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInteractiveVideoService/Models/AccessDeniedException.cs` |
| `InternalServerException` | `src/AmazonInteractiveVideoService/Models/InternalServerException.cs` |

