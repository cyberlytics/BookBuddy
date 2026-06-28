using System.Diagnostics.CodeAnalysis;
using Microsoft.Data.SqlClient;

namespace BookBuddy.Api.Infrastructure;

[ExcludeFromCodeCoverage]
public static class DataSeeder
{
    public static async Task SeedAsync(string connectionString)
    {
        using var conn = new SqlConnection(connectionString);
        await conn.OpenAsync();

        if (await AlreadySeeded(conn)) return;

        await InsertGenre(conn, 1, "Unterhaltung");
        await InsertGenre(conn, 2, "Wissen");
        await InsertGenre(conn, 3, "Lernen");
        await InsertGenre(conn, 4, "Kinder");
        await InsertGenre(conn, 5, "Comics");
        await InsertGenre(conn, 6, "Freizeit");
        await InsertGenre(conn, 7, "Reise & Sprache");

        var alice   = await InsertUser(conn, "alice",   "password123");
        var bob     = await InsertUser(conn, "bob",     "password123");
        var charlie = await InsertUser(conn, "charlie", "password123");
        var diana   = await InsertUser(conn, "diana",   "password123");

        // Friendships: alice-bob, alice-charlie, bob-diana
        await InsertFriendship(conn, alice, bob);
        await InsertFriendship(conn, alice, charlie);
        await InsertFriendship(conn, bob,   diana);

        // Alice's books
        var hobbit = await InsertBook(conn, alice, "Der Hobbit",                           "J.R.R. Tolkien",         "978-3-608-93271-8", genreId: 1);
        await        InsertBook(conn, alice, "1984",                                        "George Orwell",          "978-3-548-23410-4", genreId: 1);
        await        InsertBook(conn, alice, "Harry Potter und der Stein der Weisen",       "J.K. Rowling",           "978-3-551-35401-5", genreId: 1);

        // Bob's books
        await InsertBook(conn, bob, "Red Rising",    "Pierce Brown", "978-0-345-53955-1", genreId: 1);
        await InsertBook(conn, bob, "Golden Son",    "Pierce Brown", "978-0-345-53957-5", genreId: 1);
        await InsertBook(conn, bob, "Morning Star",  "Pierce Brown", "978-0-345-53959-9", genreId: 1);
        await InsertBook(conn, bob, "Iron Gold",     "Pierce Brown", "978-0-425-28593-7", genreId: 1);
        await InsertBook(conn, bob, "Dark Age",      "Pierce Brown", "978-0-425-28596-8", genreId: 1);
        await InsertBook(conn, bob, "Light Bringer", "Pierce Brown", "978-0-425-28599-9", genreId: 1);

        // Charlie's books
        await InsertBook(conn, charlie, "Das Parfum", "Patrick Süskind",            "978-3-257-22800-7", genreId: 1);
        await InsertBook(conn, charlie, "Faust",       "Johann Wolfgang von Goethe", "978-3-150-00002-5", genreId: 1);

        // Diana's books
        await InsertBook(conn, diana, "Der Name der Rose", "Umberto Eco",     "978-3-446-23336-3", genreId: 1);
        await InsertBook(conn, diana, "Sofies Welt",        "Jostein Gaarder", "978-3-423-62006-3", genreId: 2);

        // Active loan: bob borrowed Der Hobbit from alice
        await InsertLoan(conn, hobbit, alice, bob);
    }

    private static async Task<bool> AlreadySeeded(SqlConnection conn)
    {
        using var cmd = new SqlCommand(
            "SELECT COUNT(*) FROM Users WHERE Username = 'alice' AND DeletedAt IS NULL", conn);
        return (int)(await cmd.ExecuteScalarAsync())! > 0;
    }

    private static async Task InsertGenre(SqlConnection conn, int id, string name)
    {
        using var cmd = new SqlCommand(
            "INSERT INTO Genres (GenreID, Name) VALUES (@id, @name)", conn);
        cmd.Parameters.AddWithValue("@id",   id);
        cmd.Parameters.AddWithValue("@name", name);
        await cmd.ExecuteNonQueryAsync();
    }

    private static async Task<int> InsertUser(SqlConnection conn, string username, string password)
    {
        var hash = PasswordHasher.Hash(password);
        using var cmd = new SqlCommand(
            "INSERT INTO Users (Username, PasswordHash) OUTPUT INSERTED.UserID VALUES (@u, @h)", conn);
        cmd.Parameters.AddWithValue("@u", username);
        cmd.Parameters.AddWithValue("@h", hash);
        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    private static async Task InsertFriendship(SqlConnection conn, int a, int b)
    {
        var userA = Math.Min(a, b);
        var userB = Math.Max(a, b);
        using var cmd = new SqlCommand(
            "INSERT INTO Friendships (UserA, UserB, CreatedBy) VALUES (@a, @b, @a)", conn);
        cmd.Parameters.AddWithValue("@a", userA);
        cmd.Parameters.AddWithValue("@b", userB);
        await cmd.ExecuteNonQueryAsync();
    }

    private static async Task<int> InsertBook(SqlConnection conn, int ownerId, string title, string author, string? isbn = null, int? genreId = null)
    {
        using var cmd = new SqlCommand("""
            INSERT INTO Books (OwnerID, Title, Author, ISBN, GenreID)
            OUTPUT INSERTED.BookID
            VALUES (@owner, @title, @author, @isbn, @genre)
            """, conn);
        cmd.Parameters.AddWithValue("@owner",  ownerId);
        cmd.Parameters.AddWithValue("@title",  title);
        cmd.Parameters.AddWithValue("@author", author);
        cmd.Parameters.AddWithValue("@isbn",   (object?)isbn ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@genre",  (object?)genreId ?? DBNull.Value);
        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    private static async Task InsertLoan(SqlConnection conn, int bookId, int ownerId, int borrowerId)
    {
        using var cmd = new SqlCommand(
            "INSERT INTO Loans (BookID, OwnerID, BorrowerID) VALUES (@book, @owner, @borrower)", conn);
        cmd.Parameters.AddWithValue("@book",     bookId);
        cmd.Parameters.AddWithValue("@owner",    ownerId);
        cmd.Parameters.AddWithValue("@borrower", borrowerId);
        await cmd.ExecuteNonQueryAsync();
    }
}
