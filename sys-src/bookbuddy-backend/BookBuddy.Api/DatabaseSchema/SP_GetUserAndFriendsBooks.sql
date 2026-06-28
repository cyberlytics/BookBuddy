--EXEC GetUserAndFriendsBooks @UserID = 2;

DROP PROCEDURE IF EXISTS GetUserAndFriendsBooks;
GO

CREATE PROCEDURE GetUserAndFriendsBooks
    @UserID INT
AS
BEGIN
    SET NOCOUNT ON;

	SELECT
	  b.BookID,
	  b.Title AS [BookTitle],
	  b.Author AS [BookAuthor],
	  b.ISBN AS [BookISBN],
	  b.Description AS [BookDescription],
	  b.GenreID AS [BookGenreID],
	  b.Cover AS [BookCover],
	  b.IsMarked AS [BookIsMarked],
	  b.OwnerID AS [BookOwnerID],
	  ou.Username AS [BookOwnerUsername],
	  ou.DisplayName AS [BookOwnerDisplayName],
	  l.LoanStart,
	  l.BorrowerID AS [LoanBorrowerID],
	  bu.Username AS [LoanBorrowerUsername],
	  bu.DisplayName AS [LoanBorrowerDisplayName]

	FROM Books b
	INNER JOIN Users ou ON ou.UserID = b.OwnerID AND ou.DeletedAt IS NULL
	LEFT JOIN ActiveLoans l ON l.BookID = b.BookID
	LEFT JOIN Users bu ON bu.UserID = l.BorrowerID AND bu.DeletedAt IS NULL

	WHERE b.DeletedAt IS NULL
	AND (b.OwnerID = @UserID  --own books
		 OR b.OwnerID IN (  --friends books
			 SELECT f.FriendID
			 FROM ActiveUserFriendRelations f
			 WHERE f.UserID = @UserID
			)
	)
	ORDER BY b.BookID;

END;
GO
