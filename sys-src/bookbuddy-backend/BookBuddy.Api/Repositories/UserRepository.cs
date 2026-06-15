using System.Data;
using Microsoft.Data.SqlClient;
using BookBuddy.Api.Models;

namespace BookBuddy.Api.Repositories;

public class UserRepository : IUserRepository
{
    private const int SqlUniqueViolation = 2627;
    private const int SqlUniqueIndexViolation = 2601;

    private readonly string _connectionString;

    public UserRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Default")!;
    }

    public async Task<int?> CreateAsync(string username, byte[] passwordHash)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand(
            "INSERT INTO Users (Username, PasswordHash) OUTPUT INSERTED.UserID VALUES (@username, @hash)",
            conn);
        cmd.Parameters.AddWithValue("@username", username);
        cmd.Parameters.AddWithValue("@hash", passwordHash);

        try
        {
            return (int)(await cmd.ExecuteScalarAsync())!;
        }
        catch (SqlException ex) when (ex.Number is SqlUniqueViolation or SqlUniqueIndexViolation)
        {
            return null; // username already taken (active)
        }
    }

    public async Task<UserResponse?> GetByIdAsync(int userId)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand(
            "SELECT UserID, Username FROM Users WHERE UserID = @id AND DeletedAt IS NULL",
            conn);
        cmd.Parameters.AddWithValue("@id", userId);

        using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return null;

        return new UserResponse(reader.GetInt32(0), reader.GetString(1));
    }

    public async Task<bool> UpdatePasswordAsync(int userId, byte[] passwordHash)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand(
            "UPDATE Users SET PasswordHash = @hash WHERE UserID = @id AND DeletedAt IS NULL",
            conn);
        cmd.Parameters.AddWithValue("@hash", passwordHash);
        cmd.Parameters.AddWithValue("@id", userId);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<(int UserId, byte[] PasswordHash)?> GetForLoginAsync(string username)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand(
            "SELECT UserID, PasswordHash FROM Users WHERE Username = @u AND DeletedAt IS NULL",
            conn);
        cmd.Parameters.AddWithValue("@u", username);

        using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        var userId = reader.GetInt32(0);
        var hash = (byte[])reader[1];

        return (userId, hash);
    }

    public async Task<bool> SoftDeleteAsync(int userId)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand(
            "UPDATE Users SET DeletedAt = SYSUTCDATETIME() WHERE UserID = @id AND DeletedAt IS NULL",
            conn);
        cmd.Parameters.AddWithValue("@id", userId);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    // Calls the GetUserLibrary stored procedure (test case for the SP pattern;
    // the other repository methods still use inline SQL for now).
    public async Task<IEnumerable<LibraryBookResponse>> GetLibraryAsync(int userId)
    {
        var books = new List<LibraryBookResponse>();

        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand("GetUserLibrary", conn)
        {
            CommandType = CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("@UserID", userId);

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            books.Add(new LibraryBookResponse(
                BookId: reader.GetInt32(reader.GetOrdinal("BookID")),
                OwnerId: reader.GetInt32(reader.GetOrdinal("OwnerID")),
                OwnerUsername: reader.GetString(reader.GetOrdinal("OwnerUsername")),
                Title: reader.GetString(reader.GetOrdinal("Title")),
                Author: GetNullableString(reader, "Author"),
                Isbn: GetNullableString(reader, "ISBN"),
                LoanedToId: GetNullableInt(reader, "LoanedToId"),
                LoanedToUsername: GetNullableString(reader, "LoanedToUsername")));
        }

        return books;
    }

    private static string? GetNullableString(SqlDataReader r, string column)
    {
        var i = r.GetOrdinal(column);
        return r.IsDBNull(i) ? null : r.GetString(i);
    }

    private static int? GetNullableInt(SqlDataReader r, string column)
    {
        var i = r.GetOrdinal(column);
        return r.IsDBNull(i) ? null : r.GetInt32(i);
    }
}
