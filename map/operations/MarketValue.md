<!-- Generated file — do not edit; regenerated with the SDK. -->

# MarketValue — operations

Accessor: `client.MarketValue` · Source: `src/Carsxe/Api/MarketValue.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetMarketValue

- **Auth**: `options.ApiKeyQuery` OR `options.X402Payment` OR anonymous
- **Signature**: `GetMarketValue(GetMarketValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Vin`
- **Query params (wire ← C#)**: `vin` ← `Vin`, `format` ← `Format`
- **Returns**: `MarketvalueResponse`
- **Error**: `ApiException<GetMarketValueError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 500] · `TryGetUsageLimitError([NotNullWhen(true)] out UsageLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMarketValueRequest` | `src/Carsxe/Requests/MarketValue/GetMarketValueRequest.cs` |
| `FormatVariantJgsrfi` | `src/Carsxe/Models/Enums/FormatVariantJgsrfi.cs` |
| `MarketvalueResponse` | `src/Carsxe/Models/MarketvalueResponse.cs` |
| `GetMarketValueError` | `src/Carsxe/Errors/GetMarketValueError.cs` |
| `Error` | `src/Carsxe/Models/Error.cs` |
| `UsageLimitError` | `src/Carsxe/Models/UsageLimitError.cs` |

### GetMarketValueV2

- **Auth**: `options.ApiKeyQuery` OR `options.X402Payment` OR anonymous
- **Signature**: `GetMarketValueV2(GetMarketValueV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Vin`
- **Query params (wire ← C#)**: `vin` ← `Vin`, `state` ← `State`, `mileage` ← `Mileage`, `condition` ← `Condition`
- **Returns**: `V2MarketvalueResponse`
- **Error**: `ApiException<GetMarketValueV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 404, 500, 503] · `TryGetUsageLimitError([NotNullWhen(true)] out UsageLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMarketValueV2Request` | `src/Carsxe/Requests/MarketValue/GetMarketValueV2Request.cs` |
| `ConditionGetMarketValueV2` | `src/Carsxe/Models/Enums/ConditionGetMarketValueV2.cs` |
| `V2MarketvalueResponse` | `src/Carsxe/Models/V2MarketvalueResponse.cs` |
| `GetMarketValueV2Error` | `src/Carsxe/Errors/GetMarketValueV2Error.cs` |
| `Error` | `src/Carsxe/Models/Error.cs` |
| `UsageLimitError` | `src/Carsxe/Models/UsageLimitError.cs` |

