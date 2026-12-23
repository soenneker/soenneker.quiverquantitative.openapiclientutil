using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Soenneker.QuiverQuantitative.OpenApiClient.Models;

namespace Soenneker.QuiverQuantitative.OpenApiClientUtil.Tests;

public sealed class QuiverQuantitativeOpenApiClientUtilTests
{
    [Test]
    [Arguments("""[{"Ticker":"NVDA","Amount":"1001.0"}]""")]
    [Arguments("""{"data":[{"Ticker":"NVDA","Amount":"1001.0"}],"pagination":{"page":2}}""")]
    public async Task ReadsBothCollectionShapes(string body)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(body));
        var root = await new QuiverQuantitativeParseNodeFactory().GetRootParseNodeAsync("application/json", stream);
        var trade = root.GetCollectionOfObjectValues(CongressionalTrade.CreateFromDiscriminatorValue)!.Single();
        await Assert.That(trade.Ticker).IsEqualTo("NVDA");
        await Assert.That(trade.Amount).IsEqualTo("1001.0");
    }

    [Test]
    public async Task GeneratedClientReturnsRequestedPage()
    {
        using var handler = new PageHandler();
        await using var utility = new QuiverQuantitativeOpenApiClientUtil(handler);
        var client = await utility.Get();
        var people = await client.Beta.Bulk.Congress.Politicians.GetAsync(config => config.QueryParameters.Page = 2);
        await Assert.That(handler.Url).IsEqualTo("https://example.org/beta/bulk/congress/politicians?page=2");
        await Assert.That(people!.Single().BioGuideID).IsEqualTo("S000168");
    }

    [Test]
    public async Task PreservesOrdinaryObjects()
    {
        using var stream = new MemoryStream("""{"data":[],"status":"ok"}"""u8.ToArray());
        var root = await new QuiverQuantitativeParseNodeFactory().GetRootParseNodeAsync("application/json", stream);
        await Assert.That(root.GetChildNode("status")!.GetStringValue()).IsEqualTo("ok");
    }
}

