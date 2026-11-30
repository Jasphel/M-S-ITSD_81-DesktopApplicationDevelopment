using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using EquipmentBorrowing.Domain;
using EquipmentBorrowing.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EquipmentBorrowing.Tests;

[Collection("Lab6Postgres")]
public sealed class TC6_E08_FreshConnectionsAndRestartTests
{
    private readonly HttpClient _client;

    public TC6_E08_FreshConnectionsAndRestartTests(Lab6PostgresFixture fixture)
    {
        _client = fixture.Factory.CreateClient();
    }

    [Fact]
    public async Task TC6_E08_FreshConnections_CreateBorrowAndReturn_PersistAcrossDisposedContexts()
    {
        await PostgresTestDatabase.ResetAndSeedAsync();

        var dueDate = DateTime.SpecifyKind(DateTime.Today.AddDays(2), DateTimeKind.Local)
            .ToUniversalTime()
            .ToString("yyyy-MM-dd");

        // 1. Issue borrowing via API
        var borrowRes = await _client.PostAsJsonAsync(
            "/api/v1/borrowings",
            new { studentId = "4", equipmentId = "2", expectedReturnDate = dueDate });
        Assert.Equal(HttpStatusCode.Created, borrowRes.StatusCode);

        var created = JsonSerializer.Deserialize<JsonElement>(await borrowRes.Content.ReadAsStringAsync());
        var borrowingId = int.Parse(created.GetProperty("id").GetString()!);

        // 2. First fresh context verifies active borrowing & unavailable item
        await using (var ctx1 = PostgresTestDatabase.CreateFreshContext())
        {
            var b = await ctx1.Borrowings.SingleAsync(x => x.Id == borrowingId);
            Assert.Equal(BorrowingStatus.Active, b.Status);
            Assert.False((await ctx1.Equipment.SingleAsync(e => e.Id == 2)).IsAvailable);
        }

        // 3. Return via API
        var returnRes = await _client.PostAsync($"/api/v1/borrowings/{borrowingId}/return", content: null);
        Assert.Equal(HttpStatusCode.OK, returnRes.StatusCode);

        // 4. Second fresh context verifies returned status & restored availability
        await using (var ctx2 = PostgresTestDatabase.CreateFreshContext())
        {
            var bReturned = await ctx2.Borrowings.SingleAsync(x => x.Id == borrowingId);
            Assert.Equal(BorrowingStatus.Returned, bReturned.Status);
            Assert.NotNull(bReturned.ActualReturnDate);
            Assert.True((await ctx2.Equipment.SingleAsync(e => e.Id == 2)).IsAvailable);
        }
    }
}