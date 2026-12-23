using Soenneker.QuiverQuantitative.OpenApiClient;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.QuiverQuantitative.OpenApiClientUtil.Abstract;

/// <summary>
/// Exposes a cached OpenAPI client instance.
/// </summary>
public interface IQuiverQuantitativeOpenApiClientUtil : IDisposable, IAsyncDisposable
{
    /// <summary>Returns the typed client. Paginated responses expose the current page of items. Use the HTTP client for metadata.</summary>
    ValueTask<QuiverQuantitativeOpenApiClient> Get(CancellationToken cancellationToken = default);
}

