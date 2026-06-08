using BookBuddy.Api.Models;

namespace BookBuddy.Api.Repositories;

public interface IUserRepository
{
    /// <summary>Returns the new UserID, or null if the username is already taken.</summary>
    Task<int?> CreateAsync(string username, byte[] passwordHash);

    Task<UserResponse?> GetByIdAsync(int userId);

    /// <summary>Returns false if no active user with that id exists.</summary>
    Task<bool> UpdatePasswordAsync(int userId, byte[] passwordHash);

    /// <summary>Soft-delete. Returns false if no active user with that id exists.</summary>
    Task<bool> SoftDeleteAsync(int userId);

    Task<IEnumerable<LibraryBookResponse>> GetLibraryAsync(int userId);
}
