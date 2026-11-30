using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using EquipmentBorrowing.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EquipmentBorrowing.Tests;

[Collection("Lab6Postgres")]
public sealed class TC6_E06_OptionalAndProtectedFieldsTests
{
    private readonly HttpClient _client;

    public TC6_E06_OptionalAndProtectedFieldsTests(Lab6PostgresFixture fixture)
    {
        _client = fixture.Factory.CreateClient();
    }

    [Fact]
    public async Task TC6_E06_OptionalAndProtectedFields_UpdateEquipment_PreservesAvailabilityAndHistory()
    {
        await PostgresTestDatabase.ResetAndSeedAsync();

        // E1 starts unavailable (IsAvailable = false) with active borrowing #1
        bool availabilityBefore;
        int borrowingsBefore;
        await using (var beforeDb = PostgresTestDatabase.CreateFreshContext())
        {
            availabilityBefore = (await beforeDb.Equipment.SingleAsync(e => e.Id == 1)).IsAvailable;
            borrowingsBefore = await beforeDb.Borrowings.CountAsync(b => b.EquipmentId == 1);
            Assert.False(availabilityBefore);
            Assert.Equal(1, borrowingsBefore);
        }

        // Update E1 metadata with null/empty description
        var updateRes = await _client.PutAsJsonAsync(
            "/api/v1/equipment/1",
            new { equipmentCode = "EQ-001", name = "Camera Pro", description = (string?)null });
        var updateBody = await updateRes.Content.ReadAsStringAsync();
        Assert.True(
            updateRes.StatusCode == HttpStatusCode.OK,
            $"Expected 200 OK on PUT /api/v1/equipment/1, got {(int)updateRes.StatusCode}: {updateBody}");

        var updatedJson = JsonSerializer.Deserialize<JsonElement>(updateBody);
        Assert.Equal("Camera Pro", updatedJson.GetProperty("name").GetString());
        Assert.False(updatedJson.GetProperty("isAvailable").GetBoolean());

        // Fresh DB readback confirms availability flag and borrowing history are preserved
        await using var afterDb = PostgresTestDatabase.CreateFreshContext();
        var e1After = await afterDb.Equipment.SingleAsync(e => e.Id == 1);
        Assert.Equal("Camera Pro", e1After.Name);
        Assert.Equal(availabilityBefore, e1After.IsAvailable);
        Assert.Equal(borrowingsBefore, await afterDb.Borrowings.CountAsync(b => b.EquipmentId == 1));
    }
}