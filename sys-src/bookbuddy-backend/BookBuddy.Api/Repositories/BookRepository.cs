using Microsoft.Data.SqlClient;
using BookBuddy.Api.Models;

namespace BookBuddy.Api.Repositories;

public class BookRepository : IBookRepository
{
    private readonly string _connectionString;

    public BookRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Default")!;
    }

    public async Task<IEnumerable<Book>> GetAllAsync()
    {
        var books = new List<Book>();

        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand(
            "SELECT BookID, OwnerID, Title, Author, ISBN, Description, CreatedAt FROM Books WHERE DeletedAt IS NULL",
            conn);
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
            books.Add(MapBook(reader));

        return books;
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand(
            "SELECT BookID, OwnerID, Title, Author, ISBN, Description, CreatedAt FROM Books WHERE BookID = @id AND DeletedAt IS NULL",
            conn);
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = await cmd.ExecuteReaderAsync();

        return await reader.ReadAsync() ? MapBook(reader) : null;
    }

    private static Book MapBook(SqlDataReader r) => new()
    {
        BookID      = r.GetInt32(0),
        OwnerID     = r.GetInt32(1),
        Title       = r.GetString(2),
        Author      = r.IsDBNull(3) ? null : r.GetString(3),
        ISBN        = r.IsDBNull(4) ? null : r.GetString(4),
        Description = r.IsDBNull(5) ? null : r.GetString(5),
        CreatedAt   = r.GetDateTime(6)
    };
}
