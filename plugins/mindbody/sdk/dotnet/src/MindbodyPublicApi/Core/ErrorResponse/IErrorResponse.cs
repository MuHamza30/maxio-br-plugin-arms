using System.Threading;
using System.Threading.Tasks;
using MindbodyPublicApi.Core.Models;

namespace MindbodyPublicApi.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
