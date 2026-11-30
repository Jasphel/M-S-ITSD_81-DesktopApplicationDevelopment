using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using EquipmentBorrowing.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EquipmentBorrowing.Tests;

public sealed class TC6_U08_InvalidReturnDateTests : IClassFixture<Lab6ApiFactory>
{
    private readonly HttpClient _client;

    public TC6_U08_InvalidReturnDateTests(Lab6ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task TC6_U08_InvalidReturnDate_DueToday_RejectedWithBadRequestAndNoDbChanges()
    {
        await PostgresTestDatabase.ResetAndSeedAsync();

        // BR-11: expectedReturnDate must be strictly later than today
        var payload = new
        {
            studentId = "4",
            equipmentId = "2",
            expectedReturnDate = DateTime.Today.ToString("yyyy-MM-dd")
        };

        var response = await _client.PostAsJsonAsync("/api/v1/borrowings", payload);
        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.BadRequest,
            $"Expected 400 Bad Request, got {(int)response.StatusCode} ({response.StatusCode}): {body}");

        var errorJson = JsonSerializer.Deserialize<JsonElement>(body);
        Assert.Equal("invalid_date", errorJson.GetProperty("code").GetString());
        Assert.Equal("Expected return date must be later than today.", errorJson.GetProperty("message").GetString());

        // Fresh DB readback: E2 remains available and total borrowings stays at 4
        await using var freshDb = PostgresTestDatabase.CreateFreshContext();
        var e2 = await freshDb.Equipment.SingleAsync(e => e.Id == 2);
        Assert.True(e2.IsAvailable);

        var totalBorrowings = await freshDb.Borrowings.CountAsync();
        Assert.Equal(4, totalBorrowings);
    }
}