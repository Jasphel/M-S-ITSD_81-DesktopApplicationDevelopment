using System.Net;
using System.Net.Http.Json;
using EquipmentBorrowing.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EquipmentBorrowing.Tests;

[Collection("Lab6Postgres")]
public sealed class TC6_E07_TransportAndUncertainOutcomeTests
{
    private readonly HttpClient _client;

    public TC6_E07_TransportAndUncertainOutcomeTests(Lab6PostgresFixture fixture)
    {
        _client = fixture.Factory.CreateClient();
    }

    [Fact]
    public async Task TC6_E07_TransportFailure_UnreachableEndpointThrowsWithoutHttpResponseAndLeavesDbClean()
    {
        await PostgresTestDatabase.ResetAndSeedAsync();

        // Controlled unreachable transport double (unused loopback port)
        using var unreachableClient = new HttpClient
        {
            BaseAddress = new Uri("http://127.0.0.1:59999"),
            Timeout = TimeSpan.FromSeconds(2)
        };

        var payload = new
        {
            studentId = "4",
            equipmentId = "2",
            expectedReturnDate = "2026-12-03"
        };

        var ex = await Assert.ThrowsAnyAsync<Exception>(async () =>
        {
            await unreachableClient.PostAsJsonAsync("/api/v1/borrowings", payload);
        });
        Assert.True(ex is HttpRequestException or TaskCanceledException);

        // Verify fresh PostgreSQL state has no unintended changes
        await using var freshDb = PostgresTestDatabase.CreateFreshContext();
        Assert.Equal(4, await freshDb.Borrowings.CountAsync());
        Assert.True((await freshDb.Equipment.SingleAsync(e => e.Id == 2)).IsAvailable);

        // Confirm real API client remains healthy
        var healthCheck = await _client.GetAsync("/api/v1/equipment");
        Assert.Equal(HttpStatusCode.OK, healthCheck.StatusCode);
    }
}