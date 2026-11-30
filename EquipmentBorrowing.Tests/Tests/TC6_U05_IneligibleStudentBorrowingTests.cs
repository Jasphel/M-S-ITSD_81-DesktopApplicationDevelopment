using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using EquipmentBorrowing.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EquipmentBorrowing.Tests;

public sealed class TC6_U05_IneligibleStudentBorrowingTests : IClassFixture<Lab6ApiFactory>
{
    private readonly HttpClient _client;

    public TC6_U05_IneligibleStudentBorrowingTests(Lab6ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task TC6_U05_IneligibleStudent_S2TriesBorrowingE2_RejectedWithConflictAndNoDbChanges()
    {
        await PostgresTestDatabase.ResetAndSeedAsync();

        // S2 = student ID "2" (ST-200 Ben, IsAllowedToBorrow = false), E2 = equipment ID "2" (EQ-002 Laptop, available)
        var payload = new
        {
            studentId = "2",
            equipmentId = "2",
            expectedReturnDate = DateTime.Today.AddDays(2).ToString("yyyy-MM-dd")
        };

        var response = await _client.PostAsJsonAsync("/api/v1/borrowings", payload);
        var body = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.Conflict,
            $"Expected 409 Conflict, got {(int)response.StatusCode} ({response.StatusCode}): {body}");

        var errorJson = JsonSerializer.Deserialize<JsonElement>(body);
        Assert.Equal("business_rule", errorJson.GetProperty("code").GetString());
        Assert.Equal("StudentNotAllowedToBorrow", errorJson.GetProperty("message").GetString());

        // Fresh DB readback: E2 remains available and borrowing count stays at 4
        await using var freshDb = PostgresTestDatabase.CreateFreshContext();
        var e2 = await freshDb.Equipment.SingleAsync(e => e.Id == 2);
        Assert.True(e2.IsAvailable);

        var totalBorrowings = await freshDb.Borrowings.CountAsync();
        Assert.Equal(4, totalBorrowings);
    }
}