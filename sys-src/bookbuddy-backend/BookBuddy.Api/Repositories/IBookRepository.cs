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
    Task<BookDto?> GetByIdAsync(int id);

    Task<int> CreateAsync(CreateBookRequest request, int ownerId);

    /// <summary>Returns false if no active book with that id exists.</summary>
    Task<bool> UpdateAsync(int bookId, UpdateBookRequest request);

    /// <summary>Returns false if no active book owned by ownerId exists.</summary>
    Task<bool> DeleteAsync(int bookId, int ownerId);

    Task<IEnumerable<BookDto>> GetLibraryAsync(int userId);

    Task<LoanResult> LoanAsync(int bookId, int? borrowerId);

    /// <summary>Returns false if the book has no active loan (nothing to return).</summary>
    Task<bool> ReturnLoanAsync(int bookId);
}
