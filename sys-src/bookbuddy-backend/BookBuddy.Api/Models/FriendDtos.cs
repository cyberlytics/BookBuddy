namespace BookBuddy.Api.Models;

public record FriendResponse(int UserId, string Username);

public record AddFriendRequest(int UserId);
