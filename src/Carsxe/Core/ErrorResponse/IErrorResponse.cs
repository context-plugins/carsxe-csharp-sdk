using System.Threading;
using System.Threading.Tasks;
using Carsxe.Core.Models;

namespace Carsxe.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
