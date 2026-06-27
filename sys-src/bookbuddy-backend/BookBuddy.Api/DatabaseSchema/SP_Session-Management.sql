DROP PROCEDURE IF EXISTS CreateSession;
GO

CREATE PROCEDURE CreateSession
    @UserID INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @SessionID UNIQUEIDENTIFIER = NEWID();

    INSERT INTO Sessions (SessionID, UserID, CreatedAt, ExpiresAt)
    VALUES
    (
        @SessionID,
        @UserID,
        SYSUTCDATETIME(),
        DATEADD(HOUR, 1, SYSUTCDATETIME())
    );

    -- Return generated SessionID
    SELECT @SessionID AS SessionID;
END;
GO



DROP PROCEDURE IF EXISTS ValidateAndRefreshSession;
GO

CREATE PROCEDURE ValidateAndRefreshSession
    @SessionID UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @UserID INT;

    -- 1. Delete all expired sessions
    -- NOTE: This will later be moved to a scheduled job (e.g. SQL Agent task or background cron job)
    DELETE FROM Sessions
    WHERE ExpiresAt <= SYSUTCDATETIME();

    -- 2. Check if the requested session still exists (after deletion)
    SELECT @UserID = UserID
    FROM Sessions
    WHERE SessionID = @SessionID;

    -- 3. If not found -> session is invalid
    IF @UserID IS NULL
    BEGIN
        SELECT
            CAST(0 AS BIT) AS IsValid,
            NULL AS UserID;
        RETURN;
    END

    -- 4. Extend the valid session by 1 hour from now
    UPDATE Sessions
    SET ExpiresAt = DATEADD(HOUR, 1, SYSUTCDATETIME())
    WHERE SessionID = @SessionID;

    -- 5. Return the result
    SELECT
        CAST(1 AS BIT) AS IsValid,
        @UserID AS UserID;
END;
GO



DROP PROCEDURE IF EXISTS DeleteSession;
GO

CREATE PROCEDURE DeleteSession
    @SessionID UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM Sessions
    WHERE SessionID = @SessionID;
END;
GO
