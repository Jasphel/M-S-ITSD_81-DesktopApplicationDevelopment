using EquipmentBorrowing.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace EquipmentBorrowing.Tests.Fixtures;

public static class PostgresTestDatabase
{
    private static readonly SemaphoreSlim ResetLock = new(1, 1);

    public static string GetConnectionString()
    {
        var conn = Environment.GetEnvironmentVariable("EBS_CONNECTION_STRING");
        if (string.IsNullOrWhiteSpace(conn))
        {
            throw new InvalidOperationException(
                "Set EBS_CONNECTION_STRING to your isolated Lab 6 PostgreSQL test database before running tests.");
        }

        if (!conn.Contains("Test", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Safety guard: EBS_CONNECTION_STRING must point to an isolated test database containing 'Test' in its name.");
        }

        return conn;
    }

    public static BorrowingDbContext CreateFreshContext()
    {
        var options = new DbContextOptionsBuilder<BorrowingDbContext>()
            .UseNpgsql(GetConnectionString())
            .Options;

        return new BorrowingDbContext(options);
    }

    public static async Task ResetAndSeedAsync()
    {
        await ResetLock.WaitAsync();
        try
        {
            NpgsqlConnection.ClearAllPools();

            await using var db = CreateFreshContext();
            await db.Database.MigrateAsync();

            await db.Database.ExecuteSqlRawAsync(
                """
                DELETE FROM "Borrowings";
                DELETE FROM "Equipment";
                DELETE FROM "Students";
                """);

            await db.Students.AddRangeAsync(Lab6FixtureData.CreateStudents());
            await db.Equipment.AddRangeAsync(Lab6FixtureData.CreateEquipment());
            await db.SaveChangesAsync();

            await db.Borrowings.AddRangeAsync(Lab6FixtureData.CreateBorrowings());
            await db.SaveChangesAsync();

            await db.Database.ExecuteSqlRawAsync(
                """
                SELECT setval(pg_get_serial_sequence('"Students"', 'Id'), COALESCE((SELECT MAX("Id") FROM "Students"), 1), true);
                SELECT setval(pg_get_serial_sequence('"Equipment"', 'Id'), COALESCE((SELECT MAX("Id") FROM "Equipment"), 1), true);
                SELECT setval(pg_get_serial_sequence('"Borrowings"', 'Id'), COALESCE((SELECT MAX("Id") FROM "Borrowings"), 1), true);
                """);

            NpgsqlConnection.ClearAllPools();
        }
        finally
        {
            ResetLock.Release();
        }
    }

    public static async Task ClearAllDataAsync()
    {
        await ResetLock.WaitAsync();
        try
        {
            NpgsqlConnection.ClearAllPools();

            await using var db = CreateFreshContext();
            await db.Database.MigrateAsync();

            await db.Database.ExecuteSqlRawAsync(
                """
                DELETE FROM "Borrowings";
                DELETE FROM "Equipment";
                DELETE FROM "Students";
                """);

            NpgsqlConnection.ClearAllPools();
        }
        finally
        {
            ResetLock.Release();
        }
    }
}