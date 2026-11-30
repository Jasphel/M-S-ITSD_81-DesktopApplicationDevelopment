using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using EquipmentBorrowing.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EquipmentBorrowing.Tests;

public sealed class TC6_U12_StudentApiTests : IClassFixture<Lab6ApiFactory>
{
    private readonly HttpClient _client;

    public TC6_U12_StudentApiTests(Lab6ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task TC6_U12_StudentsApi_ListToggleEligibilityAndNotFound_WorkAsExpected()
    {
        await PostgresTestDatabase.ResetAndSeedAsync();

        // 1. List seeded students (S1-S4)
        var listRes = await _client.GetAsync("/api/v1/students");
        var listBody = await listRes.Content.ReadAsStringAsync();
        Assert.True(
            listRes.StatusCode == HttpStatusCode.OK,
            $"Expected 200 OK for GET /api/v1/students, got {(int)listRes.StatusCode}: {listBody}");

        var students = JsonSerializer.Deserialize<List<JsonElement>>(listBody);
        Assert.NotNull(students);
        Assert.Equal(4, students!.Count);

        // 2. Toggle eligibility on Student 2 (ST-200 Ben, initially isEligible = false) -> true
        var patchRes = await _client.PatchAsJsonAsync("/api/v1/students/2/eligibility", new { isEligible = true });
        var patchBody = await patchRes.Content.ReadAsStringAsync();
        Assert.True(
            patchRes.StatusCode == HttpStatusCode.OK,
            $"Expected 200 OK for PATCH eligibility, got {(int)patchRes.StatusCode}: {patchBody}");

        var patchedStudent = JsonSerializer.Deserialize<JsonElement>(patchBody);
        Assert.True(patchedStudent.GetProperty("isEligible").GetBoolean());

        await using (var freshDb = PostgresTestDatabase.CreateFreshContext())
        {
            var s2 = await freshDb.Students.SingleAsync(s => s.Id == 2);
            Assert.True(s2.IsAllowedToBorrow);
        }

        // 3. Non-existent student ID -> 404 Not Found
        var notFoundRes = await _client.GetAsync("/api/v1/students/99999");
        Assert.Equal(HttpStatusCode.NotFound, notFoundRes.StatusCode);
    }
}