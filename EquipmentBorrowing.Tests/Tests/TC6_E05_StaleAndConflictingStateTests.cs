using System.Net;
using System.Net.Http.Json;
using EquipmentBorrowing.Domain;
using EquipmentBorrowing.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EquipmentBorrowing.Tests;

[Collection("Lab6Postgres")]
public sealed class TC6_E05_StaleAndConflictingStateTests
{
    private readonly HttpClient _client;

    public TC6_E05_StaleAndConflictingStateTests(Lab6PostgresFixture fixture)
    {
        _client = fixture.Factory.CreateClient();
    }

    [Fact]
    public async Task TC6_E05_StaleAndConflictingState_SecondBorrowConflictAndDbCheck_LeavesSingleActiveRecord()
    {
        await PostgresTestDatabase.ResetAndSeedAsync();

        var dueDate = DateTime.SpecifyKind(DateTime.Today.AddDays(2), DateTimeKind.Local)
            .ToUniversalTime()
            .ToString("yyyy-MM-dd");

        // First borrow of E2 by S4 succeeds (201 Created)
        var firstRes = await _client.PostAsJsonAsync(
            "/api/v1/borrowings",
            new { studentId = "4", equipmentId = "2", expectedReturnDate = dueDate });
        Assert.Equal(HttpStatusCode.Created, firstRes.StatusCode);

        // Stale/conflicting request by S1 to borrow the now-unavailable E2 -> 409 Conflict
        var staleConflictRes = await _client.PostAsJsonAsync(
            "/api/v1/borrowings",
            new { studentId = "1", equipmentId = "2", expectedReturnDate = dueDate });
        Assert.Equal(HttpStatusCode.Conflict, staleConflictRes.StatusCode);

        // Fresh DB verification: only one active borrowing for E2, and E6 remains available
        await using var freshDb = PostgresTestDatabase.CreateFreshContext();
        var activeE2Count = await freshDb.Borrowings
            .CountAsync(b => b.EquipmentId == 2 && b.Status == BorrowingStatus.Active);
        Assert.Equal(1, activeE2Count);

        var e6 = await freshDb.Equipment.SingleAsync(e => e.Id == 6);
        Assert.True(e6.IsAvailable);
    }
}