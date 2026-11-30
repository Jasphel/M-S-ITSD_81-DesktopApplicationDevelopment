using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using EquipmentBorrowing.Domain;
using EquipmentBorrowing.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EquipmentBorrowing.Tests;

public sealed class TC6_U07_BorrowingLimitTests : IClassFixture<Lab6ApiFactory>
{
    private readonly HttpClient _client;

    public TC6_U07_BorrowingLimitTests(Lab6ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task TC6_U07_BorrowingLimit_S4ReachesMax3ActiveAndTries4th_RejectedWithConflict()
    {
        await PostgresTestDatabase.ResetAndSeedAsync();

        var dueDate = DateTime.Today.AddDays(2).ToString("yyyy-MM-dd");
        var initialEquipIds = new[] { "2", "6", "7" };

        // Borrow 3 available items for S4 ("4") -> all 3 should succeed with 201 Created
        foreach (var equipId in initialEquipIds)
        {
            var borrowRes = await _client.PostAsJsonAsync("/api/v1/borrowings", new
            {
                studentId = "4",
                equipmentId = equipId,
                expectedReturnDate = dueDate
            });

            var borrowBody = await borrowRes.Content.ReadAsStringAsync();
            Assert.True(
                borrowRes.StatusCode == HttpStatusCode.Created,
                $"Expected 201 Created when borrowing equipment {equipId}, got {(int)borrowRes.StatusCode}: {borrowBody}");
        }

        // Attempt a 4th active borrowing for S4 using available E3 ("3") -> must fail with 409 BorrowingLimitReached
        var fourthRes = await _client.PostAsJsonAsync("/api/v1/borrowings", new
        {
            studentId = "4",
            equipmentId = "3",
            expectedReturnDate = dueDate
        });

        var fourthBody = await fourthRes.Content.ReadAsStringAsync();
        Assert.True(
            fourthRes.StatusCode == HttpStatusCode.Conflict,
            $"Expected 409 Conflict on 4th borrowing, got {(int)fourthRes.StatusCode} ({fourthRes.StatusCode}): {fourthBody}");

        var errorJson = JsonSerializer.Deserialize<JsonElement>(fourthBody);
        Assert.Equal("business_rule", errorJson.GetProperty("code").GetString());
        Assert.Equal("BorrowingLimitReached", errorJson.GetProperty("message").GetString());

        // Fresh DB readback: S4 still has exactly 3 active borrowings, and E3 remains available
        await using var freshDb = PostgresTestDatabase.CreateFreshContext();
        var s4ActiveCount = await freshDb.Borrowings
            .CountAsync(b => b.StudentId == 4 && b.Status == BorrowingStatus.Active);
        Assert.Equal(3, s4ActiveCount);

        var e3 = await freshDb.Equipment.SingleAsync(e => e.Id == 3);
        Assert.True(e3.IsAvailable);
    }
}