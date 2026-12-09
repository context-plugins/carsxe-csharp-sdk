<!-- Generated file — do not edit; regenerated with the SDK. -->

# History — operations

Accessor: `client.History` · Source: `src/Carsxe/Api/History.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetVehicleHistory

- **Auth**: `options.ApiKeyQuery` OR `options.X402Payment` OR anonymous
- **Signature**: `GetVehicleHistory(GetVehicleHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Vin`
- **Query params (wire ← C#)**: `vin` ← `Vin`, `format` ← `Format`
- **Returns**: `HistoryResponse`
- **Error**: `ApiException<GetVehicleHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 500] · `TryGetUsageLimitError([NotNullWhen(true)] out UsageLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetVehicleHistoryRequest` | `src/Carsxe/Requests/History/GetVehicleHistoryRequest.cs` |
| `FormatVariantJgsrfi` | `src/Carsxe/Models/Enums/FormatVariantJgsrfi.cs` |
| `HistoryResponse` | `src/Carsxe/Models/HistoryResponse.cs` |
| `GetVehicleHistoryError` | `src/Carsxe/Errors/GetVehicleHistoryError.cs` |
| `Error` | `src/Carsxe/Models/Error.cs` |
| `UsageLimitError` | `src/Carsxe/Models/UsageLimitError.cs` |

