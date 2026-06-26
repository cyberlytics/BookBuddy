namespace BookBuddy.Api.Models;

public record CreateUserRequest(string Username, string Password);

public record CreateUserResponse(int UserId);

public record UserResponse(int UserId, string Username);

public record UpdateUserRequest(string? Username, string? Password);
