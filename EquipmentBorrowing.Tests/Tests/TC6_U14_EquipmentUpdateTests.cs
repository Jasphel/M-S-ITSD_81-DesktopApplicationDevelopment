using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using EquipmentBorrowing.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EquipmentBorrowing.Tests;

public sealed class TC6_U14_EquipmentUpdateTests : IClassFixture<Lab6ApiFactory>
{
    private readonly HttpClient _client;

    public TC6_U14_EquipmentUpdateTests(Lab6ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task TC6_U14_UpdateEquipment_ExistingAndMissing_UpdatesDbOrReturnsNotFound()
    {
        await PostgresTestDatabase.ResetAndSeedAsync();

        var updatePayload = new
        {
            equipmentCode = "EQ-002",
            name = "Gaming Laptop",
            description = "Updated lab laptop"
        };

        var updateRes = await _client.PutAsJsonAsync("/api/v1/equipment/2", updatePayload);
        var updateBody = await updateRes.Content.ReadAsStringAsync();
        Assert.True(
            updateRes.StatusCode == HttpStatusCode.OK,
            $"Expected 200 OK on PUT /api/v1/equipment/2, got {(int)updateRes.StatusCode}: {updateBody}");

        var updated = JsonSerializer.Deserialize<JsonElement>(updateBody);
        Assert.Equal("Gaming Laptop", updated.GetProperty("name").GetString());
        Assert.Equal("Updated lab laptop", updated.GetProperty("description").GetString());

        await using (var freshDb = PostgresTestDatabase.CreateFreshContext())
        {
            var e2 = await freshDb.Equipment.SingleAsync(e => e.Id == 2);
            Assert.Equal("Gaming Laptop", e2.Name);
        }

        // Missing equipment -> 404 Not Found
        var missingRes = await _client.PutAsJsonAsync("/api/v1/equipment/99999", updatePayload);
        Assert.Equal(HttpStatusCode.NotFound, missingRes.StatusCode);
    }
}