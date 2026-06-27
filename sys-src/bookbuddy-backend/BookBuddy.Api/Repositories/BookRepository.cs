using Microsoft.Data.SqlClient;
using BookBuddy.Api.Models;
using System.Data;

namespace BookBuddy.Api.Repositories;

public class BookRepository : IBookRepository
{
    private readonly string _connectionString;

    public BookRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Default")!;
    }

    public async Task<BookDto?> GetByIdAsync(int id)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand("""
            SELECT
                b.BookID, b.Title, b.Author, b.ISBN, b.Description, b.GenreID, b.Cover, b.IsMarked,
                b.OwnerID, ou.Username AS OwnerUsername, ou.DisplayName AS OwnerDisplayName,
                l.BorrowerID AS LoanBorrowerID, bu.Username AS LoanBorrowerUsername, bu.DisplayName AS LoanBorrowerDisplayName
            FROM Books b
            INNER JOIN Users ou ON ou.UserID = b.OwnerID AND ou.DeletedAt IS NULL
            LEFT JOIN ActiveLoans l ON l.BookID = b.BookID
            LEFT JOIN Users bu ON bu.UserID = l.BorrowerID AND bu.DeletedAt IS NULL
            WHERE b.BookID = @id AND b.DeletedAt IS NULL
            """, conn);
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapBookDto(reader) : null;
    }

    public async Task<int> CreateAsync(CreateBookRequest request, int ownerId)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        var genreId = request.GenreId is null or 0 ? (object)DBNull.Value : request.GenreId;
        using var cmd = new SqlCommand("""
            INSERT INTO Books (OwnerID, Title, Author, ISBN, Description, GenreID, Cover, IsMarked)
            OUTPUT INSERTED.BookID
            VALUES (@owner, @title, @author, @isbn, @desc, @genre, @cover, @isMarked)
            """, conn);
        cmd.Parameters.AddWithValue("@owner", ownerId);
        cmd.Parameters.AddWithValue("@title", request.Title);
        cmd.Parameters.AddWithValue("@author", (object?)request.Author ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@isbn", (object?)request.Isbn ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@desc", (object?)request.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@genre", genreId);
        cmd.Parameters.AddWithValue("@cover", (object?)request.Cover ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@isMarked", request.IsMarked);

        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    public async Task<bool> UpdateAsync(int bookId, UpdateBookRequest request)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        // COALESCE: only non-null fields in payload are changed.
        // GenreID special: null = don't change, 0 = clear (set NULL), 1+ = set value.
        // IsMarked: null = don't change, true/false = update.
        using var cmd = new SqlCommand("""
            UPDATE Books
            SET Title       = COALESCE(@title, Title),
                Author      = COALESCE(@author, Author),
                ISBN        = COALESCE(@isbn, ISBN),
                Description = COALESCE(@desc, Description),
                Cover       = COALESCE(@cover, Cover),
                GenreID     = CASE WHEN @genreProvided = 0 THEN GenreID
                                   WHEN @genre = 0         THEN NULL
                                   ELSE @genre END,
                IsMarked    = CASE WHEN @isMarkedProvided = 0 THEN IsMarked ELSE @isMarked END
            WHERE BookID = @id AND DeletedAt IS NULL
            """, conn);
        cmd.Parameters.AddWithValue("@title", (object?)request.Title ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@author", (object?)request.Author ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@isbn", (object?)request.Isbn ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@desc", (object?)request.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@cover", (object?)request.Cover ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@genreProvided", request.GenreId.HasValue ? 1 : 0);
        cmd.Parameters.AddWithValue("@genre", request.GenreId ?? 0);
        cmd.Parameters.AddWithValue("@isMarkedProvided", request.IsMarked.HasValue ? 1 : 0);
        cmd.Parameters.AddWithValue("@isMarked", request.IsMarked ?? false);
        cmd.Parameters.AddWithValue("@id", bookId);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int bookId, int ownerId)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand(
            "UPDATE Books SET DeletedAt = SYSUTCDATETIME() WHERE BookID = @id AND OwnerID = @owner AND DeletedAt IS NULL",
            conn);
        cmd.Parameters.AddWithValue("@id", bookId);
        cmd.Parameters.AddWithValue("@owner", ownerId);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<IEnumerable<BookDto>> GetLibraryAsync(int userId)
    {
        var result = new List<BookDto>();
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand("GetUserAndFriendsBooks", conn)
        {
            CommandType = CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("@UserID", userId);
        using var r = await cmd.ExecuteReaderAsync();

        while (await r.ReadAsync())
            result.Add(MapBookDtoFromSp(r));

        return result;
    }

    public async Task<LoanResult> LoanAsync(int bookId, int? borrowerId)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        // Book must exist; grab its owner for the loan row.
        using var ownerCmd = new SqlCommand(
            "SELECT OwnerID FROM Books WHERE BookID = @id AND DeletedAt IS NULL",
            conn);
        ownerCmd.Parameters.AddWithValue("@id", bookId);
        var ownerObj = await ownerCmd.ExecuteScalarAsync();
        if (ownerObj is null) return LoanResult.NotFound;

        // Reject if there is already an open loan.
        using var openCmd = new SqlCommand(
            "SELECT COUNT(*) FROM Loans WHERE BookID = @id AND LoanEnd IS NULL",
            conn);
        openCmd.Parameters.AddWithValue("@id", bookId);
        if ((int)(await openCmd.ExecuteScalarAsync())! > 0) return LoanResult.AlreadyLoaned;

        using var insertCmd = new SqlCommand("""
            INSERT INTO Loans (BookID, OwnerID, BorrowerID)
            VALUES (@id, @owner, @borrower)
            """, conn);
        insertCmd.Parameters.AddWithValue("@id", bookId);
        insertCmd.Parameters.AddWithValue("@owner", (int)ownerObj);
        insertCmd.Parameters.AddWithValue("@borrower", (object?)borrowerId ?? DBNull.Value);
        await insertCmd.ExecuteNonQueryAsync();

        return LoanResult.Success;
    }

    public async Task<bool> ReturnLoanAsync(int bookId)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand(
            "UPDATE Loans SET LoanEnd = SYSUTCDATETIME() WHERE BookID = @id AND LoanEnd IS NULL",
            conn);
        cmd.Parameters.AddWithValue("@id", bookId);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    private static BookDto MapBookDto(SqlDataReader r)
    {
        int? loanBorrowerId = r.IsDBNull(r.GetOrdinal("LoanBorrowerID"))
            ? null : r.GetInt32(r.GetOrdinal("LoanBorrowerID"));

        UserResponse? loanTo = loanBorrowerId.HasValue
            ? new UserResponse(
                loanBorrowerId.Value,
                r.GetString(r.GetOrdinal("LoanBorrowerUsername")),
                r.IsDBNull(r.GetOrdinal("LoanBorrowerDisplayName")) ? null : r.GetString(r.GetOrdinal("LoanBorrowerDisplayName")))
            : null;

        return new BookDto(
            r.GetInt32(r.GetOrdinal("BookID")),
            new UserResponse(
                r.GetInt32(r.GetOrdinal("OwnerID")),
                r.GetString(r.GetOrdinal("OwnerUsername")),
                r.IsDBNull(r.GetOrdinal("OwnerDisplayName")) ? null : r.GetString(r.GetOrdinal("OwnerDisplayName"))),
            r.GetString(r.GetOrdinal("Title")),
            r.IsDBNull(r.GetOrdinal("Author")) ? "" : r.GetString(r.GetOrdinal("Author")),
            r.IsDBNull(r.GetOrdinal("ISBN")) ? null : r.GetString(r.GetOrdinal("ISBN")),
            r.IsDBNull(r.GetOrdinal("Description")) ? null : r.GetString(r.GetOrdinal("Description")),
            r.IsDBNull(r.GetOrdinal("GenreID")) ? null : r.GetInt32(r.GetOrdinal("GenreID")),
            r.IsDBNull(r.GetOrdinal("Cover")) ? null : r.GetString(r.GetOrdinal("Cover")),
            loanTo,
            r.GetBoolean(r.GetOrdinal("IsMarked"))
        );
    }

    private static BookDto MapBookDtoFromSp(SqlDataReader r)
    {
        int? loanBorrowerId = r.IsDBNull(r.GetOrdinal("LoanBorrowerID"))
            ? null : r.GetInt32(r.GetOrdinal("LoanBorrowerID"));

        UserResponse? loanTo = loanBorrowerId.HasValue
            ? new UserResponse(
                loanBorrowerId.Value,
                r.GetString(r.GetOrdinal("LoanBorrowerUsername")),
                r.IsDBNull(r.GetOrdinal("LoanBorrowerDisplayName")) ? null : r.GetString(r.GetOrdinal("LoanBorrowerDisplayName")))
            : null;

        return new BookDto(
            r.GetInt32(r.GetOrdinal("BookID")),
            new UserResponse(
                r.GetInt32(r.GetOrdinal("BookOwnerID")),
                r.GetString(r.GetOrdinal("BookOwnerUsername")),
                r.IsDBNull(r.GetOrdinal("BookOwnerDisplayName")) ? null : r.GetString(r.GetOrdinal("BookOwnerDisplayName"))),
            r.GetString(r.GetOrdinal("BookTitle")),
            r.IsDBNull(r.GetOrdinal("BookAuthor")) ? "" : r.GetString(r.GetOrdinal("BookAuthor")),
            r.IsDBNull(r.GetOrdinal("BookISBN")) ? null : r.GetString(r.GetOrdinal("BookISBN")),
            r.IsDBNull(r.GetOrdinal("BookDescription")) ? null : r.GetString(r.GetOrdinal("BookDescription")),
            r.IsDBNull(r.GetOrdinal("BookGenreID")) ? null : r.GetInt32(r.GetOrdinal("BookGenreID")),
            r.IsDBNull(r.GetOrdinal("BookCover")) ? null : r.GetString(r.GetOrdinal("BookCover")),
            loanTo,
            r.GetBoolean(r.GetOrdinal("BookIsMarked"))
        );
    }
}
