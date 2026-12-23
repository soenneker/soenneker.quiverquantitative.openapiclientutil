using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.QuiverQuantitative.HttpClients.Abstract;
using Soenneker.QuiverQuantitative.OpenApiClientUtil.Abstract;
using Soenneker.QuiverQuantitative.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.QuiverQuantitative.OpenApiClientUtil;

public sealed class QuiverQuantitativeOpenApiClientUtil : IQuiverQuantitativeOpenApiClientUtil
{
    private readonly AsyncSingleton<QuiverQuantitativeOpenApiClient> _client;

    public QuiverQuantitativeOpenApiClientUtil(IQuiverQuantitativeOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<QuiverQuantitativeOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), new QuiverQuantitativeParseNodeFactory(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new QuiverQuantitativeOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<QuiverQuantitativeOpenApiClient> Get(CancellationToken cancellationToken = default)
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


