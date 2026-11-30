using System.Net;
using System.Net.Http.Json;
using System.Text;
using EquipmentBorrowing.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EquipmentBorrowing.Tests;

[Collection("Lab6Postgres")]
public sealed class TC6_E03_ProtocolErrorsTests
{
    private readonly HttpClient _client;

    public TC6_E03_ProtocolErrorsTests(Lab6PostgresFixture fixture)
    {
        _client = fixture.Factory.CreateClient();
    }

    [Fact]
    public async Task TC6_E03_ProtocolErrors_MalformedMissingMethodAndConflict_ReturnExpectedStatusesAndPreserveDb()
    {
        await PostgresTestDatabase.ResetAndSeedAsync();

        // Malformed JSON -> 400 Bad Request
        var malformedContent = new StringContent("{ invalid json ", Encoding.UTF8, "application/json");
        var badJsonRes = await _client.PostAsync("/api/v1/borrowings", malformedContent);
        Assert.Equal(HttpStatusCode.BadRequest, badJsonRes.StatusCode);

        // Missing resource -> 404 Not Found
        var missingRes = await _client.GetAsync("/api/v1/equipment/99999");
        Assert.Equal(HttpStatusCode.NotFound, missingRes.StatusCode);

        // Unknown route -> 404 Not Found
        var unknownRouteRes = await _client.GetAsync("/api/v1/does-not-exist");
        Assert.Equal(HttpStatusCode.NotFound, unknownRouteRes.StatusCode);

        // Unsupported method on existing route -> 405 Method Not Allowed
        var deleteCatalogRes = await _client.DeleteAsync("/api/v1/equipment");
        Assert.Equal(HttpStatusCode.MethodNotAllowed, deleteCatalogRes.StatusCode);

        // Business conflict (ineligible student S2 borrowing E2) -> 409 Conflict
        var pastOrTodayDate = DateTime.SpecifyKind(DateTime.Today.AddDays(2), DateTimeKind.Local)
            .ToUniversalTime()
            .ToString("yyyy-MM-dd");
        var conflictRes = await _client.PostAsJsonAsync(
            "/api/v1/borrowings",
            new { studentId = "2", equipmentId = "2", expectedReturnDate = pastOrTodayDate });
        Assert.Equal(HttpStatusCode.Conflict, conflictRes.StatusCode);

        // Fresh DB state remains unchanged
        await using var freshDb = PostgresTestDatabase.CreateFreshContext();
        Assert.Equal(4, await freshDb.Students.CountAsync());
        Assert.Equal(7, await freshDb.Equipment.CountAsync());
        Assert.Equal(4, await freshDb.Borrowings.CountAsync());
    }
}