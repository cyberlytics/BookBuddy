using BookBuddy.Api.Controllers;
using BookBuddy.Api.Models;
using BookBuddy.Api.Repositories;
using NSubstitute;

namespace BookBuddy.Tests.Unit;

public class GenreControllerTests
{
    private readonly IGenreRepository _repo = Substitute.For<IGenreRepository>();
    private GenreController Controller() => new(_repo);

    [Fact]
    public async Task GetAll_ReturnsAllGenres()
    {
        var genres = new List<Genre>
        {
            new(1, "Unterhaltung"),
            new(2, "Wissen"),
            new(3, "Lernen"),
            new(4, "Kinder"),
            new(5, "Comics"),
            new(6, "Freizeit"),
            new(7, "Reise & Sprache"),
        };
        _repo.GetAllAsync().Returns(genres);

        var result = await Controller().GetAll();

        Assert.Equal(genres, result);
    }

    [Fact]
    public async Task GetAll_Empty_ReturnsEmptyList()
    {
        _repo.GetAllAsync().Returns(new List<Genre>());

        var result = await Controller().GetAll();

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetAll_ReturnsCorrectGenreCount()
    {
        var genres = Enumerable.Range(1, 7)
            .Select(i => new Genre(i, $"Genre{i}"))
            .ToList();
        _repo.GetAllAsync().Returns(genres);

        var result = await Controller().GetAll();

        Assert.Equal(7, result.Count());
    }
}
