using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using EquipmentBorrowing.Domain;
using EquipmentBorrowing.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EquipmentBorrowing.Tests;

public sealed class TC6_U04_MultiBorrowingTests : IClassFixture<Lab6ApiFactory>
{
    private readonly HttpClient _client;

    public TC6_U04_MultiBorrowingTests(Lab6ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task TC6_U04_MultiBorrowing_S4BorrowsE6AndE7_CreatesActiveRecordsAndUpdatesEquipment()
    {
        await PostgresTestDatabase.ResetAndSeedAsync();

        var localDueDate = DateTime.Today.AddDays(2);
        var payload = new
        {
            studentId = "4",
            equipmentIds = new[] { "6", "7" },
            expectedReturnDate = localDueDate.ToString("yyyy-MM-dd")
        };

        var response = await _client.PostAsJsonAsync("/api/v1/checkout-requests", payload);
        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.Created,
            $"Expected 201 Created, got {(int)response.StatusCode} ({response.StatusCode}): {body}");

        var root = JsonSerializer.Deserialize<JsonElement>(body);
        var borrowingsArray = root.GetProperty("borrowings").EnumerateArray().ToList();
        Assert.Equal(2, borrowingsArray.Count);

        var borrowedEquipIds = borrowingsArray
            .Select(b => b.GetProperty("equipmentId").GetString()!)
            .OrderBy(id => id)
            .ToArray();
        Assert.Equal(["6", "7"], borrowedEquipIds);
        Assert.All(borrowingsArray, b => Assert.Equal("Active", b.GetProperty("status").GetString()));

        // Fresh DB readback: S4 has 2 active borrowings (E6 & E7), both marked unavailable
        await using var freshDb = PostgresTestDatabase.CreateFreshContext();

        var s4Borrowings = await freshDb.Borrowings
            .Where(b => b.StudentId == 4 && b.Status == BorrowingStatus.Active)
            .OrderBy(b => b.EquipmentId)
            .ToListAsync();

        Assert.Equal(2, s4Borrowings.Count);
        Assert.Equal([6, 7], s4Borrowings.Select(b => b.EquipmentId).ToArray());

        var e6 = await freshDb.Equipment.SingleAsync(e => e.Id == 6);
        var e7 = await freshDb.Equipment.SingleAsync(e => e.Id == 7);
        Assert.False(e6.IsAvailable);
        Assert.False(e7.IsAvailable);
    }
}