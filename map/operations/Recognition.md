<!-- Generated file — do not edit; regenerated with the SDK. -->

# Recognition — operations

Accessor: `client.Recognition` · Source: `src/Carsxe/Api/Recognition.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### RecognizePlate

- **Auth**: `options.ApiKeyQuery` OR `options.X402Payment` OR anonymous
- **Signature**: `RecognizePlate(RecognizePlateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `PlaterecognitionResponse`
- **Error**: `ApiException<RecognizePlateError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 500] · `TryGetUsageLimitError([NotNullWhen(true)] out UsageLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RecognizePlateRequest` | `src/Carsxe/Requests/Recognition/RecognizePlateRequest.cs` |
| `PlaterecognitionRequest` | `src/Carsxe/Models/PlaterecognitionRequest.cs` |
| `PlaterecognitionResponse` | `src/Carsxe/Models/PlaterecognitionResponse.cs` |
| `RecognizePlateError` | `src/Carsxe/Errors/RecognizePlateError.cs` |
| `Error` | `src/Carsxe/Models/Error.cs` |
| `UsageLimitError` | `src/Carsxe/Models/UsageLimitError.cs` |

### VinOcr

- **Auth**: `options.ApiKeyQuery` OR `options.X402Payment` OR anonymous
- **Signature**: `VinOcr(VinOcrRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `V1VinocrResponse`
- **Error**: `ApiException<VinOcrError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404] · `TryGetUsageLimitError([NotNullWhen(true)] out UsageLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `VinOcrRequest` | `src/Carsxe/Requests/Recognition/VinOcrRequest.cs` |
| `V1VinocrRequest` | `src/Carsxe/Models/V1VinocrRequest.cs` |
| `V1VinocrResponse` | `src/Carsxe/Models/V1VinocrResponse.cs` |
| `VinOcrError` | `src/Carsxe/Errors/VinOcrError.cs` |
| `Error` | `src/Carsxe/Models/Error.cs` |
| `UsageLimitError` | `src/Carsxe/Models/UsageLimitError.cs` |

