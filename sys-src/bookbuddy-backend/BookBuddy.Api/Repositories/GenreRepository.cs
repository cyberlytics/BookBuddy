using Microsoft.Data.SqlClient;
using BookBuddy.Api.Models;

namespace BookBuddy.Api.Repositories;

public class GenreRepository : IGenreRepository
{
    private readonly string _connectionString;

    public GenreRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Default")!;
    }

    public async Task<IEnumerable<Genre>> GetAllAsync()
    {
        var genres = new List<Genre>();

        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand("SELECT GenreID, Name FROM Genres ORDER BY GenreID", conn);
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
            genres.Add(new Genre(reader.GetInt32(0), reader.GetString(1)));

        return genres;
    }
}
