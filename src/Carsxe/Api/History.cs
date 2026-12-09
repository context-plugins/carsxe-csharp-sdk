using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Carsxe.Core;
using Carsxe.Core.Authentication;
using Carsxe.Core.Exceptions;
using Carsxe.Core.Models;
using Carsxe.Core.Request;
using Carsxe.Core.Response;
using Carsxe.Errors;
using Carsxe.Models;
using Carsxe.Requests.History;

namespace Carsxe.Api;

/// <summary>
/// Vehicle history reports
/// </summary>
public sealed class History
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal History(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// getVehicleHistory
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="HistoryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetVehicleHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a vehicle history report by VIN, including title, brand, junk/salvage and insurance records.
    /// </remarks>
    public Task<HistoryResponse> GetVehicleHistory(GetVehicleHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/history"),
            [],
            [new Param("vin", request.Vin), new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<HistoryResponse>(),
            GetVehicleHistoryError.Response,
            AuthScheme.Any(_auth.ApiKeyQuery, _auth.X402Payment).OrAnonymous(),
            requestOptions,
            cancellationToken);
}
