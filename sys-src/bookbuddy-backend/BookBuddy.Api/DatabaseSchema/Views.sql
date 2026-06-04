DROP VIEW IF EXISTS ActiveLoans;
GO

CREATE VIEW ActiveLoans
AS
	SELECT
	  l.LoanID,
	  l.BookID,
	  l.OwnerID,
	  l.BorrowerID,
	  l.LoanStart,
	  l.LoanEnd
	FROM Loans l
	INNER JOIN Books b ON b.BookID = l.BookID
	INNER JOIN Users uOwner ON uOwner.UserID = l.OwnerID
	LEFT JOIN Users uBorrower ON uBorrower.UserID = l.BorrowerID
	WHERE l.LoanEnd IS NULL
	AND b.DeletedAt IS NULL
	AND uOwner.DeletedAt IS NULL
	AND uBorrower.DeletedAt IS NULL
GO


DROP VIEW IF EXISTS ActiveUserFriendRelations;
GO

CREATE VIEW ActiveUserFriendRelations
AS
	SELECT UserA AS [UserID], UserB AS [FriendID]
	FROM Friendships
	WHERE DeletedAt IS NULL
	UNION ALL --ALL for better performance
	SELECT UserB, UserA --UserID, FriendID
	FROM Friendships
	WHERE DeletedAt IS NULL
GO


--DROP VIEW IF EXISTS ActiveBooks;
--GO

--CREATE VIEW ActiveBooks
--AS
--SELECT BookID, OwnerID, Title, Author, ISBN, Description, CreatedAt
--FROM Books
--WHERE DeletedAt IS NULL;
--GO


--DROP VIEW IF EXISTS ActiveUsers;
--GO

--CREATE VIEW ActiveUsers
--AS
--SELECT UserID, Username, CreatedAt
--FROM Users
--WHERE DeletedAt IS NULL;
--GO

