using BookBuddy.Api.Models;

namespace BookBuddy.Api.Repositories;

public interface IGenreRepository
{
    Task<IEnumerable<Genre>> GetAllAsync();
}
