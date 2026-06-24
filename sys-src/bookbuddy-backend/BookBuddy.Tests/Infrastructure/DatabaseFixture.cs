using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Testcontainers.MsSql;
using BookBuddy.Api.Infrastructure;

namespace BookBuddy.Tests.Infrastructure;

public class DatabaseFixture : IAsyncLifetime
{
    private readonly MsSqlContainer _container = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest")
        .Build();

    public IConfiguration Configuration { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await _container.StartAsync();

        var cs = new SqlConnectionStringBuilder(_container.GetConnectionString())
        {
            InitialCatalog = "BookBuddy",
            TrustServerCertificate = true
        }.ConnectionString;

        Configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Default"] = cs
            })
            .Build();

        await DatabaseInitializer.InitializeAsync(cs);
    }

    public Task DisposeAsync() => _container.DisposeAsync().AsTask();
}

[CollectionDefinition("Database")]
public class DatabaseCollection : ICollectionFixture<DatabaseFixture> { }
