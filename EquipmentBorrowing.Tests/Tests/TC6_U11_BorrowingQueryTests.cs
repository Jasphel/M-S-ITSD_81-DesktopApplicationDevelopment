using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using EquipmentBorrowing.Tests.Fixtures;
using Xunit;

namespace EquipmentBorrowing.Tests;

public sealed class TC6_U11_BorrowingQueryTests : IClassFixture<Lab6ApiFactory>
{
    private readonly HttpClient _client;

    public TC6_U11_BorrowingQueryTests(Lab6ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task TC6_U11_GetBorrowings_StatusFiltersAndInvalidQuery_ReturnExpectedResults()
    {
        await PostgresTestDatabase.ResetAndSeedAsync();

        // Active borrowings filter
        var activeRes = await _client.GetAsync("/api/v1/borrowings?status=Active");
        var activeBody = await activeRes.Content.ReadAsStringAsync();
        Assert.True(
            activeRes.StatusCode == HttpStatusCode.OK,
            $"Expected 200 OK for status=Active, got {(int)activeRes.StatusCode}: {activeBody}");

        var activeItems = JsonSerializer.Deserialize<List<JsonElement>>(activeBody);
        Assert.NotNull(activeItems);
        Assert.NotEmpty(activeItems!);
        Assert.All(activeItems!, item => Assert.Equal("Active", item.GetProperty("status").GetString()));

        // Returned borrowings filter
        var returnedRes = await _client.GetAsync("/api/v1/borrowings?status=Returned");
        var returnedBody = await returnedRes.Content.ReadAsStringAsync();
        Assert.True(
            returnedRes.StatusCode == HttpStatusCode.OK,
            $"Expected 200 OK for status=Returned, got {(int)returnedRes.StatusCode}: {returnedBody}");

        var returnedItems = JsonSerializer.Deserialize<List<JsonElement>>(returnedBody);
        Assert.NotNull(returnedItems);
        Assert.All(returnedItems!, item => Assert.Equal("Returned", item.GetProperty("status").GetString()));

        // Invalid status query -> 400 Bad Request with invalid_query
        var invalidRes = await _client.GetAsync("/api/v1/borrowings?status=InvalidStatus");
        var invalidBody = await invalidRes.Content.ReadAsStringAsync();
        Assert.True(
            invalidRes.StatusCode == HttpStatusCode.BadRequest,
            $"Expected 400 Bad Request for invalid status, got {(int)invalidRes.StatusCode}: {invalidBody}");

        var errorJson = JsonSerializer.Deserialize<JsonElement>(invalidBody);
        Assert.Equal("invalid_query", errorJson.GetProperty("code").GetString());
    }
}