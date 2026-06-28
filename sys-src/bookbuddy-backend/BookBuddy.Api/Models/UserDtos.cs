namespace BookBuddy.Api.Models;

public record CreateUserRequest(string Username, string Password);

public record CreateUserResponse(int UserId);

public record UserResponse(int UserId, string Username, string? DisplayName = null);

public record UpdateUserRequest(string? Username, string? Password);

public record UpdateMeRequest(string? Password, string? DisplayName);
