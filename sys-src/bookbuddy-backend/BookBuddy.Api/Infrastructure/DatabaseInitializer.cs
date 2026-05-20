using Microsoft.Data.SqlClient;

namespace BookBuddy.Api.Infrastructure;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(string connectionString)
    {
        await EnsureDatabaseExists(connectionString);

        using var conn = new SqlConnection(connectionString);
        await conn.OpenAsync();

        await CreateBooksTable(conn);
    }

    private static async Task EnsureDatabaseExists(string connectionString)
    {
        var masterConnectionString = new SqlConnectionStringBuilder(connectionString)
        {
            InitialCatalog = "master"
        }.ConnectionString;

        using var conn = new SqlConnection(masterConnectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand("""
            IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'BookBuddy')
            CREATE DATABASE BookBuddy
            """, conn);

        await cmd.ExecuteNonQueryAsync();
    }

    private static async Task CreateBooksTable(SqlConnection conn)
    {
        using var cmd = new SqlCommand("""
            IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Books' AND xtype='U')
            CREATE TABLE Books (
                Id     INT IDENTITY(1,1) PRIMARY KEY,
                Name   NVARCHAR(255) NOT NULL,
                Author NVARCHAR(255) NOT NULL,
                ISBN   NVARCHAR(50)  NOT NULL
            )
            """, conn);

        await cmd.ExecuteNonQueryAsync();
    }
}
