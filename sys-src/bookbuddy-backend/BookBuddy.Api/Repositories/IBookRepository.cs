using BookBuddy.Api.Models;

namespace BookBuddy.Api.Repositories;

public enum LoanResult
{
    Success,
    NotFound,       // book does not exist / soft-deleted
    AlreadyLoaned   // an active loan already exists
}

public interface IBookRepository
{
    Task<IEnumerable<Book>> GetAllAsync();
    Task<Book?> GetByIdAsync(int id);

    Task<int> CreateAsync(CreateBookRequest request, int OwnerId);

    /// <summary>Returns false if no active book with that id exists.</summary>
    Task<bool> UpdateAsync(int bookId, UpdateBookRequest request);

    Task<IEnumerable<LibraryBookDto>> GetLibraryAsync(int userId);

    Task<LoanResult> LoanAsync(int bookId, int? borrowerId);

    /// <summary>Returns false if the book has no active loan (nothing to return).</summary>
    Task<bool> ReturnLoanAsync(int bookId);
}
