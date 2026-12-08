using System.Net.Http;

namespace AmazonIotCore.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
