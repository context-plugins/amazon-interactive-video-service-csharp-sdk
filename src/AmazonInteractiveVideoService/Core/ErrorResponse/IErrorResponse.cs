using System.Threading;
using System.Threading.Tasks;
using AmazonInteractiveVideoService.Core.Models;

namespace AmazonInteractiveVideoService.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
