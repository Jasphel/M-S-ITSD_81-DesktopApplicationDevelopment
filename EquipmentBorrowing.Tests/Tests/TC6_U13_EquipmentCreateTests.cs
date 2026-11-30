using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using EquipmentBorrowing.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EquipmentBorrowing.Tests;

public sealed class TC6_U13_EquipmentCreateTests : IClassFixture<Lab6ApiFactory>
{
    private readonly HttpClient _client;

    public TC6_U13_EquipmentCreateTests(Lab6ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task TC6_U13_CreateEquipment_ValidAndDuplicate_ReturnsCreatedThenConflict()
    {
        await PostgresTestDatabase.ResetAndSeedAsync();

        var createPayload = new
        {
            equipmentCode = "EQ-008",
            name = "Oscilloscope",
            description = "Digital storage oscilloscope"
        };

        var createRes = await _client.PostAsJsonAsync("/api/v1/equipment", createPayload);
        var createBody = await createRes.Content.ReadAsStringAsync();
        Assert.True(
            createRes.StatusCode == HttpStatusCode.Created,
            $"Expected 201 Created, got {(int)createRes.StatusCode}: {createBody}");

        var created = JsonSerializer.Deserialize<JsonElement>(createBody);
        Assert.Equal("EQ-008", created.GetProperty("equipmentCode").GetString());
        Assert.Equal("Oscilloscope", created.GetProperty("name").GetString());
        Assert.True(created.GetProperty("isAvailable").GetBoolean());

        // Duplicate code -> 409 Conflict
        var dupRes = await _client.PostAsJsonAsync("/api/v1/equipment", createPayload);
        var dupBody = await dupRes.Content.ReadAsStringAsync();
        Assert.True(
            dupRes.StatusCode == HttpStatusCode.Conflict,
            $"Expected 409 Conflict on duplicate code, got {(int)dupRes.StatusCode}: {dupBody}");

        // Non-existent equipment -> 404 Not Found
        var missingRes = await _client.GetAsync("/api/v1/equipment/99999");
        Assert.Equal(HttpStatusCode.NotFound, missingRes.StatusCode);

        await using var freshDb = PostgresTestDatabase.CreateFreshContext();
        Assert.Equal(8, await freshDb.Equipment.CountAsync());
    }
}