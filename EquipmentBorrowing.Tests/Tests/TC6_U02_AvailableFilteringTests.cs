using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using EquipmentBorrowing.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EquipmentBorrowing.Tests;

public sealed class TC6_U02_AvailableFilteringTests : IClassFixture<Lab6ApiFactory>
{
    private readonly HttpClient _client;

    public TC6_U02_AvailableFilteringTests(Lab6ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task TC6_U02_GetAvailableEquipment_SeededAndNoneAvailable_FiltersProperly()
    {
        // 1. Seeded state: GET /api/v1/equipment?available=true -> E2, E3, E6, E7 only (excludes E1, E4, E5)
        await PostgresTestDatabase.ResetAndSeedAsync();

        var availableResponse = await _client.GetAsync("/api/v1/equipment?available=true");
        Assert.Equal(HttpStatusCode.OK, availableResponse.StatusCode);

        var availableItems = await availableResponse.Content.ReadFromJsonAsync<List<JsonElement>>();
        Assert.NotNull(availableItems);

        var actualCodes = availableItems!
            .Select(x => x.GetProperty("equipmentCode").GetString()!)
            .OrderBy(x => x)
            .ToArray();

        var expectedAvailableCodes = new[] { "EQ-002", "EQ-003", "EQ-006", "EQ-007" };
        Assert.Equal(expectedAvailableCodes, actualCodes);

        Assert.DoesNotContain("EQ-001", actualCodes);
        Assert.DoesNotContain("EQ-004", actualCodes);
        Assert.DoesNotContain("EQ-005", actualCodes);

        // 2. Make all equipment unavailable -> GET /api/v1/equipment?available=true returns []
        await PostgresTestDatabase.ResetAndSeedAsync();
        await using (var markAllUnavailableDb = PostgresTestDatabase.CreateFreshContext())
        {
            await markAllUnavailableDb.Database.ExecuteSqlRawAsync(
                """UPDATE "Equipment" SET "IsAvailable" = FALSE;""");
        }

        var noneAvailableResponse = await _client.GetAsync("/api/v1/equipment?available=true");
        Assert.Equal(HttpStatusCode.OK, noneAvailableResponse.StatusCode);

        var noneAvailableItems = await noneAvailableResponse.Content.ReadFromJsonAsync<List<JsonElement>>();
        Assert.NotNull(noneAvailableItems);
        Assert.Empty(noneAvailableItems!);

        // Reset fixture and verify no leftover side effects
        await PostgresTestDatabase.ResetAndSeedAsync();
        await using var verifyDb = PostgresTestDatabase.CreateFreshContext();
        Assert.Equal(7, await verifyDb.Equipment.CountAsync());
        Assert.Equal(4, await verifyDb.Borrowings.CountAsync());
    }
}