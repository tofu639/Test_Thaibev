IF DB_ID(N'DbExam') IS NULL
BEGIN
    CREATE DATABASE [DbExam];
END;
GO

USE [DbExam];
GO

IF OBJECT_ID(N'dbo.People', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.People
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_People PRIMARY KEY,
        FullName NVARCHAR(200) NOT NULL,
        BirthDate DATE NOT NULL,
        Age INT NOT NULL,
        Address NVARCHAR(500) NOT NULL,
        CreatedAtUtc DATETIME2 NOT NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.AppUsers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AppUsers
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AppUsers PRIMARY KEY,
        UserName NVARCHAR(100) NOT NULL,
        PasswordHash NVARCHAR(500) NOT NULL,
        CreatedAtUtc DATETIME2 NOT NULL
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_AppUsers_UserName' AND object_id = OBJECT_ID(N'dbo.AppUsers'))
BEGIN
    CREATE UNIQUE INDEX UX_AppUsers_UserName ON dbo.AppUsers (UserName);
END;
GO

IF OBJECT_ID(N'dbo.ApprovalDocuments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ApprovalDocuments
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ApprovalDocuments PRIMARY KEY,
        Title NVARCHAR(200) NOT NULL,
        Status INT NOT NULL,
        Reason NVARCHAR(1000) NULL,
        CreatedAtUtc DATETIME2 NOT NULL,
        DecidedAtUtc DATETIME2 NULL
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.ApprovalDocuments)
BEGIN
    INSERT INTO dbo.ApprovalDocuments (Title, Status, Reason, CreatedAtUtc)
    VALUES
        (N'Document 001', 1, NULL, SYSUTCDATETIME()),
        (N'Document 002', 2, N'Initial mock approval', SYSUTCDATETIME()),
        (N'Document 003', 3, N'Initial mock rejection', SYSUTCDATETIME());
END;
GO

IF OBJECT_ID(N'dbo.ProfileRecords', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ProfileRecords
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ProfileRecords PRIMARY KEY,
        FullName NVARCHAR(200) NOT NULL,
        Email NVARCHAR(320) NOT NULL,
        Phone NVARCHAR(30) NOT NULL,
        BirthDate DATE NOT NULL,
        Occupation NVARCHAR(100) NOT NULL,
        ProfileBase64 NVARCHAR(MAX) NOT NULL,
        CreatedAtUtc DATETIME2 NOT NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.QueueStates', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.QueueStates
    (
        Id INT NOT NULL CONSTRAINT PK_QueueStates PRIMARY KEY,
        CurrentCode CHAR(2) NOT NULL,
        UpdatedAtUtc DATETIME2 NOT NULL,
        RowVersion ROWVERSION NOT NULL
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.QueueStates WHERE Id = 1)
BEGIN
    INSERT INTO dbo.QueueStates (Id, CurrentCode, UpdatedAtUtc)
    VALUES (1, '00', SYSUTCDATETIME());
END;
GO

IF OBJECT_ID(N'dbo.QueueTickets', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.QueueTickets
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_QueueTickets PRIMARY KEY,
        Code CHAR(2) NOT NULL,
        CreatedAtUtc DATETIME2 NOT NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.BarcodeProducts', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BarcodeProducts
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_BarcodeProducts PRIMARY KEY,
        Code CHAR(19) NOT NULL,
        CreatedAtUtc DATETIME2 NOT NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.QrProducts', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.QrProducts
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_QrProducts PRIMARY KEY,
        Code CHAR(35) NOT NULL,
        CreatedAtUtc DATETIME2 NOT NULL
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_QrProducts_Code' AND object_id = OBJECT_ID(N'dbo.QrProducts'))
BEGIN
    CREATE UNIQUE INDEX UX_QrProducts_Code ON dbo.QrProducts (Code);
END;
GO

IF OBJECT_ID(N'dbo.ExamQuestions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ExamQuestions
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ExamQuestions PRIMARY KEY,
        Number INT NOT NULL,
        Text NVARCHAR(1000) NOT NULL,
        CorrectChoiceKey NVARCHAR(20) NOT NULL,
        ChoicesJson NVARCHAR(MAX) NOT NULL,
        CreatedAtUtc DATETIME2 NOT NULL
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.ExamQuestions)
BEGIN
    INSERT INTO dbo.ExamQuestions (Number, Text, CorrectChoiceKey, ChoicesJson, CreatedAtUtc)
    VALUES
        (1, N'Which framework is used for the frontend?', N'A', N'[{"key":"A","text":"Vue"},{"key":"B","text":"Angular"},{"key":"C","text":"React"}]', SYSUTCDATETIME()),
        (2, N'Which authentication token type is required?', N'B', N'[{"key":"A","text":"Session"},{"key":"B","text":"JWT"},{"key":"C","text":"Basic"}]', SYSUTCDATETIME());
END;
GO

IF OBJECT_ID(N'dbo.CommentEntries', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CommentEntries
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CommentEntries PRIMARY KEY,
        DisplayName NVARCHAR(100) NOT NULL,
        Message NVARCHAR(1000) NOT NULL,
        CreatedAtUtc DATETIME2 NOT NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.QuizSubmissions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.QuizSubmissions
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_QuizSubmissions PRIMARY KEY,
        ExamineeName NVARCHAR(200) NOT NULL,
        Score INT NOT NULL,
        TotalQuestions INT NOT NULL,
        CreatedAtUtc DATETIME2 NOT NULL
    );
END;
GO
