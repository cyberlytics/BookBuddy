using BookBuddy.Api.Repositories;
using BookBuddy.Tests.Infrastructure;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace BookBuddy.Tests.Integration;

[Collection("Database")]
public class GenreRepositoryTests
{
    private readonly DatabaseFixture _fixture;

    public GenreRepositoryTests(DatabaseFixture fixture) => _fixture = fixture;

    private GenreRepository Repo() => new(_fixture.Configuration);

    private async Task EnsureGenreAsync(int id, string name)
    {
        var cs = _fixture.Configuration.GetConnectionString("Default");
        using var conn = new SqlConnection(cs);
        await conn.OpenAsync();
        using var cmd = new SqlCommand(
            "IF NOT EXISTS (SELECT 1 FROM Genres WHERE GenreID = @id) INSERT INTO Genres (GenreID, Name) VALUES (@id, @name)",
            conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@name", name);
        await cmd.ExecuteNonQueryAsync();
    }

    [Fact]
    public async Task GetAllAsync_ReturnsInsertedGenre()
    {
        await EnsureGenreAsync(100, "TestGenre");

        var genres = (await Repo().GetAllAsync()).ToList();

        Assert.Contains(genres, g => g.GenreId == 100 && g.Name == "TestGenre");
    }

    [Fact]
    public async Task GetAllAsync_EachGenreHasNameAndId()
    {
        await EnsureGenreAsync(101, "TestGenre2");

        var genres = (await Repo().GetAllAsync()).ToList();

        Assert.All(genres, g =>
        {
            Assert.True(g.GenreId > 0);
            Assert.False(string.IsNullOrWhiteSpace(g.Name));
        });
    }
}
