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

        using var cmd = new SqlCommand("SELECT Id, Name, Author, ISBN FROM Books", conn);
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            books.Add(new Book
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Author = reader.GetString(2),
                ISBN = reader.GetString(3)
            });
        }

        return books;
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand("SELECT Id, Name, Author, ISBN FROM Books WHERE Id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new Book
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Author = reader.GetString(2),
                ISBN = reader.GetString(3)
            };
        }

        return null;
    }
}
