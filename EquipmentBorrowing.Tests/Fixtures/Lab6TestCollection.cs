using Xunit;

namespace EquipmentBorrowing.Tests.Fixtures;

public sealed class Lab6PostgresFixture : IAsyncLifetime
{
    public Lab6ApiFactory Factory { get; } = new();

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync()
    {
        await Factory.DisposeAsync();
    }
}

[CollectionDefinition("Lab6Postgres")]
public sealed class Lab6TestCollection : ICollectionFixture<Lab6PostgresFixture>;