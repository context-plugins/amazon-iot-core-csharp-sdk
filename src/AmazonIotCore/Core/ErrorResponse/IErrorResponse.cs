using System.Threading;
using System.Threading.Tasks;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
