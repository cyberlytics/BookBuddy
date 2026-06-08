using BookBuddy.Api.Models;

namespace BookBuddy.Api.Repositories;

public enum AddFriendResult
{
    Success,
    Conflict,       // already friends (active friendship exists)
    InvalidTarget   // self-add or friend user does not exist
}

public interface IFriendRepository
{
    Task<IEnumerable<FriendResponse>> GetFriendsAsync(int userId);

    Task<AddFriendResult> AddFriendAsync(int userId, int friendId);

    /// <summary>Returns false if no active friendship between the two exists.</summary>
    Task<bool> RemoveFriendAsync(int userId, int friendId);
}
