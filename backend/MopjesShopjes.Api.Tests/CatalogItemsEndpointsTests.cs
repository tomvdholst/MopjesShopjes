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
    public async Task GetCatalogItems_ReturnsItemsSortedByName()
    {
        // Add 3 items in non-alphabetical order
        (await PostCatalogItemAsync(name: "Milk")).EnsureSuccessStatusCode();
        (await PostCatalogItemAsync(name: "Bananas")).EnsureSuccessStatusCode();
        (await PostCatalogItemAsync(name: "Coffee")).EnsureSuccessStatusCode();

        // GET the catalog items from the API and verify their alphabetical order
        HttpResponseMessage getResponse = await _client.GetAsync("/api/catalog-items");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        List<CatalogItem>? items = await getResponse.Content.ReadFromJsonAsync<List<CatalogItem>>();
        Assert.NotNull(items);
        List<string> names = items.Select(c => c.Name).ToList();
        Assert.Equal(["Bananas", "Coffee", "Milk"], names);
    }

    [Fact]
    public async Task GetCatalogItemById_ReturnsItem_WhenItemExists()
    {
        // Post an item
        HttpResponseMessage postResponse = await PostCatalogItemAsync(name: "Eggs", defaultQuantity: 6, stepSize: 2, unit: "Piece");
        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);
        CatalogItem? createdItem = await postResponse.Content.ReadFromJsonAsync<CatalogItem>();
        Assert.NotNull(createdItem);

        // GET the item using the ID from the POST response body
        HttpResponseMessage getResponse = await _client.GetAsync($"/api/catalog-items/{createdItem.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        
        // Verify the values are correct
        CatalogItem? fetchedItem = await getResponse.Content.ReadFromJsonAsync<CatalogItem>();
        Assert.NotNull(fetchedItem);
        Assert.Equal("Eggs", fetchedItem.Name);
        Assert.Equal(6m, fetchedItem.DefaultQuantity);
        Assert.Equal(2m, fetchedItem.StepSize);
        Assert.Equal(QuantityUnit.Piece, fetchedItem.Unit);
    }

    [Fact]
    public async Task GetCatalogItemById_ReturnsNotFound_WhenItemDoesNotExist()
    {
        HttpResponseMessage getResponse = await _client.GetAsync("/api/catalog-items/9999");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task GetCatalogItemById_ReturnsNotFound_WhenIdIsNotANumber()
    {
        HttpResponseMessage getResponse = await _client.GetAsync("/api/catalog-items/abc");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task PostCatalogItem_ReturnsTrimmedNameAndLocationHeader_WhenSuccessful()
    {
        // Post a catalog item as JSON
        HttpResponseMessage postResponse = await PostCatalogItemAsync(name: " Milk ");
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
