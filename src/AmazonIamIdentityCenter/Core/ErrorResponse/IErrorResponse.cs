using System.Threading;
using System.Threading.Tasks;
using AmazonIamIdentityCenter.Core.Models;

namespace AmazonIamIdentityCenter.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
