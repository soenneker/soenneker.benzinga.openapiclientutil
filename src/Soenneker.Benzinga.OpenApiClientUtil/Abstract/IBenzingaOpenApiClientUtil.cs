using Soenneker.Benzinga.OpenApiClient;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Benzinga.OpenApiClientUtil.Abstract;

/// <summary>
/// Exposes a cached OpenAPI client instance.
/// </summary>
public interface IBenzingaOpenApiClientUtil : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached Benzinga client.</summary>
    ValueTask<BenzingaOpenApiClient> Get(CancellationToken cancellationToken = default);
}
