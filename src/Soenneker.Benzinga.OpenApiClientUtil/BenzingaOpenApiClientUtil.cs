using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Benzinga.HttpClients.Abstract;
using Soenneker.Benzinga.OpenApiClientUtil.Abstract;
using Soenneker.Benzinga.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Benzinga.OpenApiClientUtil;

public sealed class BenzingaOpenApiClientUtil : IBenzingaOpenApiClientUtil
{
    private readonly AsyncSingleton<BenzingaOpenApiClient> _client;

    public BenzingaOpenApiClientUtil(IBenzingaOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<BenzingaOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new BenzingaOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<BenzingaOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
