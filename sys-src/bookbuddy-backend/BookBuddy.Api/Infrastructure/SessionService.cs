using System.Data;
using Microsoft.Data.SqlClient;

namespace BookBuddy.Api.Infrastructure;

public class SessionService : ISessionService
{
    private readonly IConfiguration _config;

    public SessionService(IConfiguration config)
    {
        _config = config;
    }

    public async Task<Guid> CreateAsync(int userId)
    {
        var connString = _config.GetConnectionString("Default");

        using var conn = new SqlConnection(connString);
        await conn.OpenAsync();
        
        using var cmd = new SqlCommand("CreateSession", conn)
        {
            CommandType = CommandType.StoredProcedure
        };
        
        cmd.Parameters.AddWithValue("@UserID", userId);

        var result = await cmd.ExecuteScalarAsync();

        // The database generates the token
        return (Guid)result!;
    }

    public async Task<int?> ValidateAndRefreshAsync(Guid sessionId)
    {
        var connString = _config.GetConnectionString("Default");

        using var conn = new SqlConnection(connString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand("ValidateAndRefreshSession", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.AddWithValue("@SessionID", sessionId);

        using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        var isValid = reader.GetBoolean(0);
        if (!isValid)
            return null;

        return reader.IsDBNull(1) ? null : reader.GetInt32(1);
    }

    public async Task LogoutAsync(Guid sessionId)
    {
        var connString = _config.GetConnectionString("Default");

        using var conn = new SqlConnection(connString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand("DeleteSession", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.AddWithValue("@SessionID", sessionId);

        await cmd.ExecuteNonQueryAsync();
    }
}
