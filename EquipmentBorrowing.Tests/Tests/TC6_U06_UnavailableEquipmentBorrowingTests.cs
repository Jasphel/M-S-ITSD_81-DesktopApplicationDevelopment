using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using EquipmentBorrowing.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EquipmentBorrowing.Tests;

public sealed class TC6_U06_UnavailableEquipmentBorrowingTests : IClassFixture<Lab6ApiFactory>
{
    private readonly HttpClient _client;

    public TC6_U06_UnavailableEquipmentBorrowingTests(Lab6ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task TC6_U06_UnavailableEquipment_S4TriesBorrowingE1_RejectedWithConflictAndNoDbChanges()
    {
        await PostgresTestDatabase.ResetAndSeedAsync();

        // S4 = student ID "4" (ST-400 Dani, eligible), E1 = equipment ID "1" (EQ-001 Camera, IsAvailable = false)
        var payload = new
        {
            studentId = "4",
            equipmentId = "1",
            expectedReturnDate = DateTime.Today.AddDays(2).ToString("yyyy-MM-dd")
        };

        var response = await _client.PostAsJsonAsync("/api/v1/borrowings", payload);
        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.Conflict,
            $"Expected 409 Conflict, got {(int)response.StatusCode} ({response.StatusCode}): {body}");

        var errorJson = JsonSerializer.Deserialize<JsonElement>(body);
        Assert.Equal("business_rule", errorJson.GetProperty("code").GetString());
        Assert.Equal("EquipmentUnavailable", errorJson.GetProperty("message").GetString());

        // Fresh DB readback: E1 stays unavailable and total borrowings stays at 4
        await using var freshDb = PostgresTestDatabase.CreateFreshContext();
        var e1 = await freshDb.Equipment.SingleAsync(e => e.Id == 1);
        Assert.False(e1.IsAvailable);

        var totalBorrowings = await freshDb.Borrowings.CountAsync();
        Assert.Equal(4, totalBorrowings);
    }
}