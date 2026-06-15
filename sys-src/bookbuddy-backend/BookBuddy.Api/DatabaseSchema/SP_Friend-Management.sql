DROP PROCEDURE IF EXISTS AddFriend;
GO

CREATE PROCEDURE AddFriend
    @UserId INT,
    @FriendId INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @UserA INT;
    DECLARE @UserB INT;

    IF @UserId < @FriendId
    BEGIN
        SET @UserA = @UserId;
        SET @UserB = @FriendId;
    END
    ELSE
    BEGIN
        SET @UserA = @FriendId;
        SET @UserB = @UserId;
    END

    INSERT INTO Friendships (UserA, UserB, CreatedBy)
    VALUES (@UserA, @UserB, @UserId);
END;
GO


DROP PROCEDURE IF EXISTS RemoveFriend;
GO

CREATE PROCEDURE RemoveFriend
    @UserId INT,
    @FriendId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. normalize order (DB invariant)
    DECLARE @UserA INT;
    DECLARE @UserB INT;

    IF @UserId < @FriendId
    BEGIN
        SET @UserA = @UserId;
        SET @UserB = @FriendId;
    END
    ELSE
    BEGIN
        SET @UserA = @FriendId;
        SET @UserB = @UserId;
    END

    -- 2. soft delete friendship
    UPDATE Friendships
    SET 
        DeletedAt = SYSUTCDATETIME(),
        DeletedBy = @UserId
    WHERE 
        UserA = @UserA 
        AND UserB = @UserB 
        AND DeletedAt IS NULL;
END;
GO

--EXEC RemoveFriend @UserId = 3, @FriendId = 1
--SELECT @@ROWCOUNT
