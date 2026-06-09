using System.Reflection;
using Microsoft.Data.SqlClient;

namespace BookBuddy.Api.Infrastructure;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(string connectionString)
    {
        await EnsureDatabaseExists(connectionString);

        using var conn = new SqlConnection(connectionString);
        await conn.OpenAsync();

        await ExecuteSchemaAsync(conn);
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

    private static async Task ExecuteSchemaAsync(SqlConnection conn)
    {
        using var stream = typeof(DatabaseInitializer).Assembly
            .GetManifestResourceStream("BookBuddy.Api.DatabaseSchema.DatabaseSchema.Init.sql")!;
        using var reader = new StreamReader(stream);
        var sql = await reader.ReadToEndAsync();

        var batches = sql.Split(
            ["\nGO\n", "\nGO\r\n", "\r\nGO\r\n", "\r\nGO\n"],
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        foreach (var batch in batches)
        {
            if (string.IsNullOrWhiteSpace(batch)) continue;
            using var cmd = new SqlCommand(batch, conn);
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
