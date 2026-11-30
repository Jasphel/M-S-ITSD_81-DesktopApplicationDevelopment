using System.Net;
using System.Text.Json;
using EquipmentBorrowing.Domain;
using EquipmentBorrowing.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EquipmentBorrowing.Tests;

public sealed class TC6_U10_DuplicateReturnConflictTests : IClassFixture<Lab6ApiFactory>
{
    private readonly HttpClient _client;

    public TC6_U10_DuplicateReturnConflictTests(Lab6ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task TC6_U10_ReturnBorrowing_AlreadyReturned_RejectedWithConflictAndPreservesState()
    {
        await PostgresTestDatabase.ResetAndSeedAsync();

        // First return succeeds (200 OK)
        var firstReturn = await _client.PostAsync("/api/v1/borrowings/1/return", content: null);
        Assert.Equal(HttpStatusCode.OK, firstReturn.StatusCode);

        DateTime? recordedReturnDate;
        await using (var afterFirstDb = PostgresTestDatabase.CreateFreshContext())
        {
            var b1 = await afterFirstDb.Borrowings.SingleAsync(b => b.Id == 1);
            recordedReturnDate = b1.ActualReturnDate;
            Assert.Equal(BorrowingStatus.Returned, b1.Status);
            Assert.NotNull(recordedReturnDate);
        }

        // Second return on the already-returned borrowing must fail with 409 Conflict
        var secondReturn = await _client.PostAsync("/api/v1/borrowings/1/return", content: null);
        var body = await secondReturn.Content.ReadAsStringAsync();

        Assert.True(
            secondReturn.StatusCode == HttpStatusCode.Conflict,
            $"Expected 409 Conflict on duplicate return, got {(int)secondReturn.StatusCode} ({secondReturn.StatusCode}): {body}");

        var errorJson = JsonSerializer.Deserialize<JsonElement>(body);
        Assert.Equal("conflict", errorJson.GetProperty("code").GetString());
        Assert.Equal(
            "This borrowing has already been returned or changed.",
            errorJson.GetProperty("message").GetString());

        // Fresh DB readback: ActualReturnDate and E1 availability remain unchanged
        await using var finalDb = PostgresTestDatabase.CreateFreshContext();
        var b1Final = await finalDb.Borrowings.SingleAsync(b => b.Id == 1);
        Assert.Equal(BorrowingStatus.Returned, b1Final.Status);
        Assert.Equal(recordedReturnDate, b1Final.ActualReturnDate);

        var e1Final = await finalDb.Equipment.SingleAsync(e => e.Id == 1);
        Assert.True(e1Final.IsAvailable);
    }
}