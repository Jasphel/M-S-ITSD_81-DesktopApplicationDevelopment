using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using EquipmentBorrowing.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EquipmentBorrowing.Tests;

public sealed class TC6_U15_StudentRegisterTests : IClassFixture<Lab6ApiFactory>
{
    private readonly HttpClient _client;

    public TC6_U15_StudentRegisterTests(Lab6ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task TC6_U15_RegisterStudent_ValidAndDuplicate_ReturnsCreatedThenConflict()
    {
        await PostgresTestDatabase.ResetAndSeedAsync();

        var payload = new
        {
            studentNumber = "ST-500",
            fullName = "Elena Reyes",
            contact = "elena@example.edu"
        };

        var createRes = await _client.PostAsJsonAsync("/api/v1/students", payload);
        var createBody = await createRes.Content.ReadAsStringAsync();
        Assert.True(
            createRes.StatusCode == HttpStatusCode.Created,
            $"Expected 201 Created, got {(int)createRes.StatusCode}: {createBody}");

        var created = JsonSerializer.Deserialize<JsonElement>(createBody);
        Assert.Equal("ST-500", created.GetProperty("studentNumber").GetString());
        Assert.Equal("Elena Reyes", created.GetProperty("fullName").GetString());
        Assert.True(created.GetProperty("isEligible").GetBoolean());

        // Duplicate student number -> 409 Conflict
        var dupRes = await _client.PostAsJsonAsync("/api/v1/students", payload);
        var dupBody = await dupRes.Content.ReadAsStringAsync();
        Assert.True(
            dupRes.StatusCode == HttpStatusCode.Conflict,
            $"Expected 409 Conflict on duplicate student, got {(int)dupRes.StatusCode}: {dupBody}");

        await using var freshDb = PostgresTestDatabase.CreateFreshContext();
        Assert.Equal(5, await freshDb.Students.CountAsync());
    }
}