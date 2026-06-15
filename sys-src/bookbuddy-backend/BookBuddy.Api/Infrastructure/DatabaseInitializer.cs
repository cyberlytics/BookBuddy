using Microsoft.Data.SqlClient;

namespace BookBuddy.Api.Infrastructure;

public static class DatabaseInitializer
{
    // Executed in order on startup: tables first, then views, then stored
    // procedures (SPs depend on the views). All scripts are idempotent
    // (IF OBJECT_ID / DROP ... IF EXISTS), so re-running on each start is safe.
    private static readonly string[] OrderedScripts =
    [
        "BookBuddy.Api.DatabaseSchema.DatabaseSchema.Init.sql",
        "BookBuddy.Api.DatabaseSchema.Views.sql",
        "BookBuddy.Api.DatabaseSchema.SP_Session-Management.sql",
        "BookBuddy.Api.DatabaseSchema.SP_Friend-Management.sql",
        "BookBuddy.Api.DatabaseSchema.SP_GetUserLibrary.sql",
        "BookBuddy.Api.DatabaseSchema.SP_GetUserAndFriendsBooks.sql",
    ];

    public static async Task InitializeAsync(string connectionString)
    {
        await EnsureDatabaseExists(connectionString);

        using var conn = new SqlConnection(connectionString);
        await conn.OpenAsync();

        foreach (var resource in OrderedScripts)
            await ExecuteScriptAsync(conn, resource);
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

    private static async Task ExecuteScriptAsync(SqlConnection conn, string resourceName)
    {
        using var stream = typeof(DatabaseInitializer).Assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Embedded SQL resource not found: {resourceName}");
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
