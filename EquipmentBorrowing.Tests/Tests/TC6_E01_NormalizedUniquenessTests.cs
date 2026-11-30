using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using EquipmentBorrowing.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Xunit;

namespace EquipmentBorrowing.Tests;

[Collection("Lab6Postgres")]
public sealed class TC6_E01_NormalizedUniquenessTests
{
    private readonly HttpClient _client;

    public TC6_E01_NormalizedUniquenessTests(Lab6PostgresFixture fixture)
    {
        _client = fixture.Factory.CreateClient();
    }

    [Fact]
    public async Task TC6_E01_NormalizedUniqueness_DuplicateStudentAndEquipmentAndDbConstraint_RejectedCleanly()
    {
        await PostgresTestDatabase.ResetAndSeedAsync();

        // Duplicate student number (ST-100 already exists in S1) -> 409 Conflict
        var dupStudentRes = await _client.PostAsJsonAsync(
            "/api/v1/students",
            new { studentNumber = "ST-100", fullName = "Ada Copy", contact = "copy@example.test" });
        Assert.Equal(HttpStatusCode.Conflict, dupStudentRes.StatusCode);

        // Duplicate equipment code (EQ-001 already exists in E1) -> 409 Conflict
        var dupEquipRes = await _client.PostAsJsonAsync(
            "/api/v1/equipment",
            new { equipmentCode = "EQ-001", name = "Camera Copy", description = "Duplicate code" });
        Assert.Equal(HttpStatusCode.Conflict, dupEquipRes.StatusCode);

        // Direct PostgreSQL duplicate insert test on Students
        await using var freshDb = PostgresTestDatabase.CreateFreshContext();
        var initialStudentCount = await freshDb.Students.CountAsync();
        Assert.Equal(4, initialStudentCount);

        await Assert.ThrowsAnyAsync<Exception>(async () =>
        {
            await freshDb.Database.ExecuteSqlRawAsync(
                """INSERT INTO "Students" ("StudentNumber", "FullName", "Contact", "IsAllowedToBorrow") VALUES ('ST-100', 'Raw Dup', 'raw@test.local', true);""");
        });

        await using var verifyDb = PostgresTestDatabase.CreateFreshContext();
        Assert.Equal(4, await verifyDb.Students.CountAsync());
        Assert.Equal(7, await verifyDb.Equipment.CountAsync());
    }
}