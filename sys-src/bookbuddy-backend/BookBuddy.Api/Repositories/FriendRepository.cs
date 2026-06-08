using Microsoft.Data.SqlClient;
using BookBuddy.Api.Models;

namespace BookBuddy.Api.Repositories;

public class FriendRepository : IFriendRepository
{
    private const int SqlUniqueViolation = 2627;
    private const int SqlUniqueIndexViolation = 2601;
    private const int SqlForeignKeyViolation = 547;

    private readonly string _connectionString;

    public FriendRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Default")!;
    }

    // Uses the ActiveUserFriendRelations view (symmetric, both directions).
    public async Task<IEnumerable<FriendResponse>> GetFriendsAsync(int userId)
    {
        var friends = new List<FriendResponse>();

        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand("""
            SELECT u.UserID, u.Username
            FROM ActiveUserFriendRelations f
            JOIN Users u ON u.UserID = f.FriendID
            WHERE f.UserID = @id AND u.DeletedAt IS NULL
            """, conn);
        cmd.Parameters.AddWithValue("@id", userId);

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            friends.Add(new FriendResponse(reader.GetInt32(0), reader.GetString(1)));

        return friends;
    }

    public async Task<AddFriendResult> AddFriendAsync(int userId, int friendId)
    {
        if (userId == friendId) return AddFriendResult.InvalidTarget;

        // Schema enforces UserA < UserB.
        var userA = Math.Min(userId, friendId);
        var userB = Math.Max(userId, friendId);

        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand(
            "INSERT INTO Friendships (UserA, UserB, CreatedBy) VALUES (@a, @b, @createdBy)",
            conn);
        cmd.Parameters.AddWithValue("@a", userA);
        cmd.Parameters.AddWithValue("@b", userB);
        cmd.Parameters.AddWithValue("@createdBy", userId);

        try
        {
            await cmd.ExecuteNonQueryAsync();
            return AddFriendResult.Success;
        }
        catch (SqlException ex) when (ex.Number is SqlUniqueViolation or SqlUniqueIndexViolation)
        {
            return AddFriendResult.Conflict; // already friends (active)
        }
        catch (SqlException ex) when (ex.Number == SqlForeignKeyViolation)
        {
            return AddFriendResult.InvalidTarget; // friend user does not exist
        }
    }

    public async Task<bool> RemoveFriendAsync(int userId, int friendId)
    {
        var userA = Math.Min(userId, friendId);
        var userB = Math.Max(userId, friendId);

        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand("""
            UPDATE Friendships
            SET DeletedAt = SYSUTCDATETIME(), DeletedBy = @userId
            WHERE UserA = @a AND UserB = @b AND DeletedAt IS NULL
            """, conn);
        cmd.Parameters.AddWithValue("@a", userA);
        cmd.Parameters.AddWithValue("@b", userB);
        cmd.Parameters.AddWithValue("@userId", userId);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}
