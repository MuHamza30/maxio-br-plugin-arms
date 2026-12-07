using System.Net.Http;

namespace MindbodyPublicApi.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
