using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Serialization.Json;

namespace Soenneker.QuiverQuantitative.OpenApiClientUtil;

internal sealed class QuiverQuantitativeParseNodeFactory : IParseNodeFactory
{
    public string ValidContentType => "application/json";

    public async Task<IParseNode> GetRootParseNodeAsync(string contentType, Stream content, CancellationToken cancellationToken = default)
    {
        using JsonDocument document = await JsonDocument.ParseAsync(content, cancellationToken: cancellationToken);
        JsonElement root = document.RootElement;
        // Collection endpoints can return either an array or a page envelope.
        if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("pagination", out JsonElement pagination) &&
            pagination.ValueKind == JsonValueKind.Object && root.TryGetProperty("data", out JsonElement data) && data.ValueKind == JsonValueKind.Array)
            root = data;

        return new JsonParseNode(root.Clone());
    }
}

