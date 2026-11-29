using System.Net.Http.Json;
using System.Net;

namespace MopjesShopjes.Api.Tests;

public class CatalogItemsEndpointsTests : IDisposable
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public CatalogItemsEndpointsTests()
    {
        _factory = new CustomWebApplicationFactory();
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _factory.Dispose();
    }

    private Task<HttpResponseMessage> PostCatalogItemAsync(
        string? name = "Milk",
        decimal defaultQuantity = 1,
        decimal stepSize = 1,
        string unit = "Liter")
    {
        return _client.PostAsJsonAsync("/api/catalog-items", new { name, defaultQuantity, stepSize, unit });
    }

    [Fact]
    public async Task GetCatalogItems_ReturnsEmptyList_WhenNoItemsExist()
    {
        HttpResponseMessage response = await _client.GetAsync("/api/catalog-items");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        List<CatalogItem>? items = await response.Content.ReadFromJsonAsync<List<CatalogItem>>();
        Assert.NotNull(items);
        Assert.Empty(items);
    }

    [Fact]
    public async Task PostCatalogItem_ReturnsTrimmedNameAndLocationHeader_WhenSuccessful()
    {
        // Post a catalog item as JSON
        HttpResponseMessage postResponse = await _client.PostAsJsonAsync("/api/catalog-items", new { name = " Milk ", defaultQuantity = 1, stepSize = 1, unit = "Liter" });
        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);

        // Verify the returned result is valid
        CatalogItem? createdItem = await postResponse.Content.ReadFromJsonAsync<CatalogItem>();
        Assert.NotNull(createdItem);
        Assert.Equal("Milk", createdItem.Name);
        
        // Verify the Location header points to the new item
        HttpResponseMessage getResponse = await _client.GetAsync(postResponse.Headers.Location);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        CatalogItem? fetchedItem = await getResponse.Content.ReadFromJsonAsync<CatalogItem>();
        Assert.Equal(createdItem.Id, fetchedItem?.Id);
    }
}
