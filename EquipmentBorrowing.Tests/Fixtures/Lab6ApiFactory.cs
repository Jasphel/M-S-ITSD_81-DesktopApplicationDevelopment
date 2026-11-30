using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace EquipmentBorrowing.Tests.Fixtures;

public sealed class Lab6ApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var testConnection = PostgresTestDatabase.GetConnectionString();
        Environment.SetEnvironmentVariable("EBS_CONNECTION_STRING", testConnection);
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", testConnection);

        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:DefaultConnection", testConnection);

        base.ConfigureWebHost(builder);
    }
}