using Microsoft.Data.SqlClient;
using BookBuddy.Api.Models;
using System.Data;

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
    public async Task<IEnumerable<UserResponse>> GetFriendsAsync(int userId)
    {
        var friends = new List<UserResponse>();

        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand("""
            SELECT u.UserID, u.Username, u.DisplayName
            FROM ActiveUserFriendRelations f
            JOIN Users u ON u.UserID = f.FriendID
            WHERE f.UserID = @id AND u.DeletedAt IS NULL
            """, conn);
        cmd.Parameters.AddWithValue("@id", userId);

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            friends.Add(new UserResponse(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.IsDBNull(2) ? null : reader.GetString(2)));

        return friends;
    }

    public async Task<AddFriendResult> AddFriendAsync(int userId, int friendId)
    {
        if (userId == friendId) return AddFriendResult.InvalidTarget;

        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand("AddFriend", conn)
        {
            CommandType = CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("@UserId", userId);
        cmd.Parameters.AddWithValue("@FriendId", friendId);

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
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand("RemoveFriend", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.AddWithValue("@UserId", userId);
        cmd.Parameters.AddWithValue("@FriendId", friendId);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}
