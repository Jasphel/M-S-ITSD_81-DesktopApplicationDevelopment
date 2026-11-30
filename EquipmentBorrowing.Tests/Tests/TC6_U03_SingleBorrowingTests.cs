using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using EquipmentBorrowing.Domain;
using EquipmentBorrowing.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EquipmentBorrowing.Tests;

[Collection("Lab6Postgres")]
public sealed class TC6_U03_SingleBorrowingTests
{
    private readonly HttpClient _client;

    public TC6_U03_SingleBorrowingTests(Lab6PostgresFixture fixture)
    {
        _client = fixture.Factory.CreateClient();
    }

    [Fact]
    public async Task TC6_U03_SingleBorrowing_S4BorrowsE2DueDPlus2_CreatesActiveRecordAndUpdatesEquipment()
    {
        await PostgresTestDatabase.ResetAndSeedAsync();

        var localDueDate = DateTime.Today.AddDays(2);
        var requestDueDate = localDueDate.ToString("yyyy-MM-dd");
        var expectedUtcDueDate = DateTime.SpecifyKind(localDueDate, DateTimeKind.Local)
            .ToUniversalTime()
            .ToString("yyyy-MM-dd");

        var payload = new
        {
            studentId = "4",
            equipmentId = "2",
            expectedReturnDate = requestDueDate
        };

        var createResponse = await _client.PostAsJsonAsync("/api/v1/borrowings", payload);
        var createBody = await createResponse.Content.ReadAsStringAsync();
        Assert.True(
            createResponse.StatusCode == HttpStatusCode.Created,
            $"Expected 201 Created, got {(int)createResponse.StatusCode} ({createResponse.StatusCode}): {createBody}");

        var createdBorrow = JsonSerializer.Deserialize<JsonElement>(createBody);
        var createdId = createdBorrow.GetProperty("id").GetString();
        Assert.False(string.IsNullOrWhiteSpace(createdId));
        Assert.Equal("4", createdBorrow.GetProperty("studentId").GetString());
        Assert.Equal("2", createdBorrow.GetProperty("equipmentId").GetString());
        Assert.Equal(expectedUtcDueDate, createdBorrow.GetProperty("expectedReturnDate").GetString());
        Assert.Equal("Active", createdBorrow.GetProperty("status").GetString());

        Assert.NotNull(createResponse.Headers.Location);
        var getResponse = await _client.GetAsync(createResponse.Headers.Location);
        var getBody = await getResponse.Content.ReadAsStringAsync();
        Assert.True(
            getResponse.StatusCode == HttpStatusCode.OK,
            $"Expected 200 OK from Location '{createResponse.Headers.Location}', got {(int)getResponse.StatusCode}: {getBody}");

        var fetchedBorrow = JsonSerializer.Deserialize<JsonElement>(getBody);
        Assert.Equal(createdId, fetchedBorrow.GetProperty("id").GetString());
        Assert.Equal("Active", fetchedBorrow.GetProperty("status").GetString());

        await using var freshDb = PostgresTestDatabase.CreateFreshContext();

        var s4Borrowings = await freshDb.Borrowings
            .Where(b => b.StudentId == 4)
            .ToListAsync();
        Assert.Single(s4Borrowings);
        Assert.Equal(2, s4Borrowings[0].EquipmentId);
        Assert.Equal(BorrowingStatus.Active, s4Borrowings[0].Status);

        var e2 = await freshDb.Equipment.SingleAsync(e => e.Id == 2);
        Assert.False(e2.IsAvailable);
    }
}