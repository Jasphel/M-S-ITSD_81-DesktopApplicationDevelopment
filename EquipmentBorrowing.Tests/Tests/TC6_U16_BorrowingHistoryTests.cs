using System.Net;
using System.Text.Json;
using EquipmentBorrowing.Tests.Fixtures;
using Xunit;

namespace EquipmentBorrowing.Tests;

public sealed class TC6_U16_BorrowingHistoryTests : IClassFixture<Lab6ApiFactory>
{
    private readonly HttpClient _client;

    public TC6_U16_BorrowingHistoryTests(Lab6ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task TC6_U16_BorrowingHistory_StudentAndEquipmentHistoryAndNotFound_WorkAsExpected()
    {
        await PostgresTestDatabase.ResetAndSeedAsync();

        // Student 1 borrowing history -> 200 OK
        var studentHistRes = await _client.GetAsync("/api/v1/students/1/borrowings");
        var studentHistBody = await studentHistRes.Content.ReadAsStringAsync();
        Assert.True(
            studentHistRes.StatusCode == HttpStatusCode.OK,
            $"Expected 200 OK for student borrowings, got {(int)studentHistRes.StatusCode}: {studentHistBody}");

        var studentRecords = JsonSerializer.Deserialize<List<JsonElement>>(studentHistBody);
        Assert.NotNull(studentRecords);
        Assert.NotEmpty(studentRecords!);

        // Equipment 1 borrowing history -> 200 OK
        var equipHistRes = await _client.GetAsync("/api/v1/equipment/1/borrowings");
        var equipHistBody = await equipHistRes.Content.ReadAsStringAsync();
        Assert.True(
            equipHistRes.StatusCode == HttpStatusCode.OK,
            $"Expected 200 OK for equipment borrowings, got {(int)equipHistRes.StatusCode}: {equipHistBody}");

        var equipRecords = JsonSerializer.Deserialize<List<JsonElement>>(equipHistBody);
        Assert.NotNull(equipRecords);
        Assert.NotEmpty(equipRecords!);

        // Missing student & missing equipment history -> 404 Not Found
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync("/api/v1/students/99999/borrowings")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync("/api/v1/equipment/99999/borrowings")).StatusCode);
    }
}