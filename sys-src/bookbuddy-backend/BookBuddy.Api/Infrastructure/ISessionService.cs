namespace BookBuddy.Api.Infrastructure;

public interface ISessionService
{
    Task<int?> ValidateAndRefreshAsync(Guid sessionId);
    Task<Guid> CreateAsync(int userId);
    Task LogoutAsync(Guid sessionId);
}
