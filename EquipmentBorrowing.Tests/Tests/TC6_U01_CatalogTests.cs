using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using EquipmentBorrowing.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EquipmentBorrowing.Tests;

public sealed class TC6_U01_CatalogTests : IClassFixture<Lab6ApiFactory>
{
    private readonly HttpClient _client;

    public TC6_U01_CatalogTests(Lab6ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    private static string? TryGetString(JsonElement obj, params string[] names)
    {
        foreach (var prop in obj.EnumerateObject())
        {
            if (names.Any(n => string.Equals(prop.Name, n, StringComparison.OrdinalIgnoreCase)))
            {
                return prop.Value.ValueKind == JsonValueKind.String ? prop.Value.GetString() : prop.Value.ToString();
            }
        }
        return null;
    }

    private static bool? TryGetBool(JsonElement obj, params string[] names)
    {
        foreach (var prop in obj.EnumerateObject())
        {
            if (names.Any(n => string.Equals(prop.Name, n, StringComparison.OrdinalIgnoreCase))
                && (prop.Value.ValueKind is JsonValueKind.True or JsonValueKind.False))
            {
                return prop.Value.GetBoolean();
            }
        }
        return null;
    }

    [Fact]
    public async Task TC6_U01_GetCatalog_SeededAndEmpty_ReturnsExpectedItemsAndNoWrites()
    {
        await PostgresTestDatabase.ResetAndSeedAsync();

        var seededResponse = await _client.GetAsync("/api/v1/equipment");
        Assert.Equal(HttpStatusCode.OK, seededResponse.StatusCode);

        var rawJson = await seededResponse.Content.ReadAsStringAsync();
        var seededItems = JsonSerializer.Deserialize<List<JsonElement>>(rawJson);
        Assert.NotNull(seededItems);
        Assert.Equal(7, seededItems!.Count);

        var actualIdentifiers = seededItems
            .Select(x => TryGetString(x, "Identifier", "Code", "EquipmentCode", "EquipmentNumber"))
            .ToArray();

        Assert.True(
            actualIdentifiers.All(id => !string.IsNullOrWhiteSpace(id)),
            $"Could not find identifier property. Sample JSON: {rawJson}");

        var expectedIdentifiers = new[] { "EQ-001", "EQ-002", "EQ-003", "EQ-004", "EQ-005", "EQ-006", "EQ-007" };
        Assert.Equal(expectedIdentifiers.OrderBy(x => x), actualIdentifiers.OrderBy(x => x)!);

        var availabilityByCode = seededItems.ToDictionary(
            x => TryGetString(x, "Identifier", "Code", "EquipmentCode", "EquipmentNumber")!,
            x => TryGetBool(x, "IsAvailable", "Available") ?? false);

        Assert.False(availabilityByCode["EQ-001"]);
        Assert.True(availabilityByCode["EQ-002"]);
        Assert.True(availabilityByCode["EQ-003"]);
        Assert.False(availabilityByCode["EQ-004"]);
        Assert.False(availabilityByCode["EQ-005"]);
        Assert.True(availabilityByCode["EQ-006"]);
        Assert.True(availabilityByCode["EQ-007"]);

        await PostgresTestDatabase.ClearAllDataAsync();

        var emptyResponse = await _client.GetAsync("/api/v1/equipment");
        Assert.Equal(HttpStatusCode.OK, emptyResponse.StatusCode);

        var emptyItems = await emptyResponse.Content.ReadFromJsonAsync<List<JsonElement>>();
        Assert.NotNull(emptyItems);
        Assert.Empty(emptyItems!);

        await PostgresTestDatabase.ResetAndSeedAsync();
        await using var verifyDb = PostgresTestDatabase.CreateFreshContext();
        Assert.Equal(4, await verifyDb.Students.CountAsync());
        Assert.Equal(7, await verifyDb.Equipment.CountAsync());
        Assert.Equal(4, await verifyDb.Borrowings.CountAsync());
    }
}