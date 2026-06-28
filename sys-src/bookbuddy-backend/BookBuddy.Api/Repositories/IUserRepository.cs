using BookBuddy.Api.Models;

namespace BookBuddy.Api.Repositories;

public interface IUserRepository
{
    /// <summary>Returns the new UserID, or null if the username is already taken.</summary>
    Task<int?> CreateAsync(string username, byte[] passwordHash, string? displayName = null);

    Task<UserResponse?> GetByIdAsync(int userId);

    /// <summary>Returns null if no active user with that username exists.</summary>
    Task<int?> GetByUsernameAsync(string username);

    /// <summary>Returns false if no active user with that id exists.</summary>
    Task<bool> UpdatePasswordAsync(int userId, byte[] passwordHash);

    /// <summary>Returns false if no active user with that id exists.</summary>
    Task<bool> UpdateDisplayNameAsync(int userId, string? displayName);

    /// <summary>Returns false if no active user with that id exists, null if the username is already taken.</summary>
    Task<bool?> UpdateUsernameAsync(int userId, string username);

    /// <summary>Retrieves login credentials for the specified username. Returns null if no active user is found.</summary>
    Task<(int UserId, byte[] PasswordHash)?> GetForLoginAsync(string username);

    /// <summary>Soft-delete. Returns false if no active user with that id exists.</summary>
    Task<bool> SoftDeleteAsync(int userId);
}
