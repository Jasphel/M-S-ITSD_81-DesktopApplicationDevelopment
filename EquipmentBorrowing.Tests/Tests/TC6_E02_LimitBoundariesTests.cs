using System.Net;
using System.Net.Http.Json;
using EquipmentBorrowing.Domain;
using EquipmentBorrowing.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EquipmentBorrowing.Tests;

[Collection("Lab6Postgres")]
public sealed class TC6_E02_LimitBoundariesTests
{
    private readonly HttpClient _client;

    public TC6_E02_LimitBoundariesTests(Lab6PostgresFixture fixture)
    {
        _client = fixture.Factory.CreateClient();
    }

    [Fact]
    public async Task TC6_E02_LimitBoundaries_ExactLimitSucceedsAndOverLimitRejectedWithNoPartialWrites()
    {
        var dueDate = DateTime.SpecifyKind(DateTime.Today.AddDays(2), DateTimeKind.Local)
            .ToUniversalTime()
            .ToString("yyyy-MM-dd");

        // Subcase A: S3 (2 active: E4, E5) borrows E2 -> reaches 3 active (201 Created)
        await PostgresTestDatabase.ResetAndSeedAsync();
        var s3SingleRes = await _client.PostAsJsonAsync(
            "/api/v1/borrowings",
            new { studentId = "3", equipmentId = "2", expectedReturnDate = dueDate });
        Assert.Equal(HttpStatusCode.Created, s3SingleRes.StatusCode);

        await using (var dbA = PostgresTestDatabase.CreateFreshContext())
        {
            var s3Active = await dbA.Borrowings.CountAsync(b => b.StudentId == 3 && b.Status == BorrowingStatus.Active);
            Assert.Equal(3, s3Active);
        }

        // Subcase B: S1 (1 active: E1) borrows E2 and E6 -> reaches 3 active
        await PostgresTestDatabase.ResetAndSeedAsync();
        var s1First = await _client.PostAsJsonAsync(
            "/api/v1/borrowings",
            new { studentId = "1", equipmentId = "2", expectedReturnDate = dueDate });
        var s1Second = await _client.PostAsJsonAsync(
            "/api/v1/borrowings",
            new { studentId = "1", equipmentId = "6", expectedReturnDate = dueDate });
        Assert.Equal(HttpStatusCode.Created, s1First.StatusCode);
        Assert.Equal(HttpStatusCode.Created, s1Second.StatusCode);

        await using (var dbB = PostgresTestDatabase.CreateFreshContext())
        {
            var s1Active = await dbB.Borrowings.CountAsync(b => b.StudentId == 1 && b.Status == BorrowingStatus.Active);
            Assert.Equal(3, s1Active);
        }

        // Subcase C: Reset, bring S3 to exact limit of 3 active (borrow E2), then try borrowing E6 -> 409 Conflict
        await PostgresTestDatabase.ResetAndSeedAsync();
        var s3ReachLimit = await _client.PostAsJsonAsync(
            "/api/v1/borrowings",
            new { studentId = "3", equipmentId = "2", expectedReturnDate = dueDate });
        Assert.Equal(HttpStatusCode.Created, s3ReachLimit.StatusCode);

        var s3OverRes = await _client.PostAsJsonAsync(
            "/api/v1/borrowings",
            new { studentId = "3", equipmentId = "6", expectedReturnDate = dueDate });
        Assert.Equal(HttpStatusCode.Conflict, s3OverRes.StatusCode);

        await using var dbC = PostgresTestDatabase.CreateFreshContext();
        var s3FinalActive = await dbC.Borrowings.CountAsync(b => b.StudentId == 3 && b.Status == BorrowingStatus.Active);
        Assert.Equal(3, s3FinalActive);

        var e6 = await dbC.Equipment.SingleAsync(e => e.Id == 6);
        Assert.True(e6.IsAvailable);
    }
}