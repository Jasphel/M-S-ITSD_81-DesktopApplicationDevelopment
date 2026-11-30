using System.Net;
using System.Text.Json;
using EquipmentBorrowing.Domain;
using EquipmentBorrowing.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EquipmentBorrowing.Tests;

public sealed class TC6_U09_ReturnBorrowingTests : IClassFixture<Lab6ApiFactory>
{
    private readonly HttpClient _client;

    public TC6_U09_ReturnBorrowingTests(Lab6ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task TC6_U09_ReturnBorrowing_ActiveBorrowing1_MarksReturnedAndRestoresEquipmentAvailability()
    {
        await PostgresTestDatabase.ResetAndSeedAsync();

        // Seeded borrowing Id = 1 is Active for Student 1 on Equipment 1 (EQ-001, currently unavailable)
        var response = await _client.PostAsync("/api/v1/borrowings/1/return", content: null);
        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Expected 200 OK, got {(int)response.StatusCode} ({response.StatusCode}): {body}");

        var returnedJson = JsonSerializer.Deserialize<JsonElement>(body);
        Assert.Equal("1", returnedJson.GetProperty("id").GetString());
        Assert.Equal("Returned", returnedJson.GetProperty("status").GetString());
        Assert.False(string.IsNullOrWhiteSpace(returnedJson.GetProperty("returnedDate").GetString()));

        // Fresh DB readback: borrowing 1 is Returned with ActualReturnDate set, and E1 is available again
        await using var freshDb = PostgresTestDatabase.CreateFreshContext();

        var borrowing = await freshDb.Borrowings.SingleAsync(b => b.Id == 1);
        Assert.Equal(BorrowingStatus.Returned, borrowing.Status);
        Assert.NotNull(borrowing.ActualReturnDate);

        var e1 = await freshDb.Equipment.SingleAsync(e => e.Id == 1);
        Assert.True(e1.IsAvailable);
    }
}