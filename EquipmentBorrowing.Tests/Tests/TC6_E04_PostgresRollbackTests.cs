using System.Net;
using System.Net.Http.Json;
using EquipmentBorrowing.Domain;
using EquipmentBorrowing.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EquipmentBorrowing.Tests;

[Collection("Lab6Postgres")]
public sealed class TC6_E04_PostgresRollbackTests
{
    private readonly HttpClient _client;

    public TC6_E04_PostgresRollbackTests(Lab6PostgresFixture fixture)
    {
        _client = fixture.Factory.CreateClient();
    }

    [Fact]
    public async Task TC6_E04_PostgresRollback_FailedWriteAndRolledBackTx_LeaveFreshStateUnchanged()
    {
        await PostgresTestDatabase.ResetAndSeedAsync();

        // Capture baseline via fresh context
        int baselineBorrowingsCount;
        bool e2AvailableBefore;
        bool e6AvailableBefore;
        await using (var baselineDb = PostgresTestDatabase.CreateFreshContext())
        {
            baselineBorrowingsCount = await baselineDb.Borrowings.CountAsync();
            e2AvailableBefore = (await baselineDb.Equipment.SingleAsync(e => e.Id == 2)).IsAvailable;
            e6AvailableBefore = (await baselineDb.Equipment.SingleAsync(e => e.Id == 6)).IsAvailable;
        }

        // Rejected operation (ineligible S2 trying to borrow E2) must not mutate DB
        var dueDate = DateTime.SpecifyKind(DateTime.Today.AddDays(2), DateTimeKind.Local)
            .ToUniversalTime()
            .ToString("yyyy-MM-dd");
        var rejectedRes = await _client.PostAsJsonAsync(
            "/api/v1/borrowings",
            new { studentId = "2", equipmentId = "2", expectedReturnDate = dueDate });
        Assert.Equal(HttpStatusCode.Conflict, rejectedRes.StatusCode);

        // Explicit PostgreSQL transaction rolled back without commit
        await using (var txDb = PostgresTestDatabase.CreateFreshContext())
        {
            await using var tx = await txDb.Database.BeginTransactionAsync();
            await txDb.Database.ExecuteSqlRawAsync(
                """UPDATE "Equipment" SET "IsAvailable" = false WHERE "Id" = 6;""");
            await tx.RollbackAsync();
        }

        // Dispose/new context verification
        await using var verifyDb = PostgresTestDatabase.CreateFreshContext();
        Assert.Equal(baselineBorrowingsCount, await verifyDb.Borrowings.CountAsync());
        Assert.Equal(e2AvailableBefore, (await verifyDb.Equipment.SingleAsync(e => e.Id == 2)).IsAvailable);
        Assert.Equal(e6AvailableBefore, (await verifyDb.Equipment.SingleAsync(e => e.Id == 6)).IsAvailable);
    }
}