using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Soenneker.QuiverQuantitative.HttpClients.Abstract;

namespace Soenneker.QuiverQuantitative.OpenApiClientUtil.Tests;

internal sealed class PageHandler : HttpMessageHandler, IQuiverQuantitativeOpenApiHttpClient
{
    private readonly HttpClient _client;

    public PageHandler()
    {
        _client = new HttpClient(this, disposeHandler: false) { BaseAddress = new System.Uri("https://example.org/") };
    }

    public string? Url { get; private set; }

    public ValueTask<HttpClient> Get(CancellationToken cancellationToken = default) => ValueTask.FromResult(_client);

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Url = request.RequestUri?.AbsoluteUri;
        return Task.FromResult(new HttpResponseMessage
        {
            Content = new StringContent("""{"data":[{"BioGuideID":"S000168"}],"pagination":{"page":2}}""", Encoding.UTF8, "application/json")
        });
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _client.Dispose();
        base.Dispose(disposing);
    }

    public ValueTask DisposeAsync()
    {
        Dispose();
        return ValueTask.CompletedTask;
    }
}
