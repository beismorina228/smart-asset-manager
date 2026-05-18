SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        UserId INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        FullName NVARCHAR(100) NOT NULL,
        PasswordHash NVARCHAR(400) NOT NULL,
        Role NVARCHAR(20) NOT NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT(1),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT(SYSDATETIME()),
        LastLoginAt DATETIME2 NULL,
        CONSTRAINT CK_Users_Role CHECK (Role IN ('Admin', 'Staff', 'Viewer'))
    );
END
GO

IF OBJECT_ID('dbo.Categories', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Categories
    (
        CategoryId INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(60) NOT NULL UNIQUE,
        Description NVARCHAR(250) NOT NULL CONSTRAINT DF_Categories_Description DEFAULT(''),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Categories_CreatedAt DEFAULT(SYSDATETIME())
    );
END
GO

IF OBJECT_ID('dbo.Assets', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Assets
    (
        AssetId INT IDENTITY(1,1) PRIMARY KEY,
        AssetName NVARCHAR(120) NOT NULL,
        CategoryId INT NOT NULL,
        SerialNumber NVARCHAR(100) NOT NULL UNIQUE,
        BarcodeValue NVARCHAR(100) NOT NULL CONSTRAINT DF_Assets_BarcodeValue DEFAULT(''),
        Brand NVARCHAR(80) NOT NULL CONSTRAINT DF_Assets_Brand DEFAULT(''),
        Model NVARCHAR(80) NOT NULL CONSTRAINT DF_Assets_Model DEFAULT(''),
        PurchaseDate DATE NOT NULL,
        PurchasePrice DECIMAL(10,2) NOT NULL,
        Location NVARCHAR(100) NOT NULL CONSTRAINT DF_Assets_Location DEFAULT(''),
        Status NVARCHAR(30) NOT NULL,
        Notes NVARCHAR(500) NOT NULL CONSTRAINT DF_Assets_Notes DEFAULT(''),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Assets_CreatedAt DEFAULT(SYSDATETIME()),
        UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_Assets_UpdatedAt DEFAULT(SYSDATETIME()),
        CONSTRAINT FK_Assets_Categories FOREIGN KEY (CategoryId) REFERENCES dbo.Categories(CategoryId),
        CONSTRAINT CK_Assets_Status CHECK (Status IN ('Available', 'Borrowed', 'In Maintenance', 'Damaged', 'Lost')),
        CONSTRAINT CK_Assets_Price CHECK (PurchasePrice >= 0)
    );
END
GO

IF OBJECT_ID('dbo.Borrowers', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Borrowers
    (
        BorrowerId INT IDENTITY(1,1) PRIMARY KEY,
        FirstName NVARCHAR(60) NOT NULL,
        LastName NVARCHAR(60) NOT NULL,
        BorrowerType NVARCHAR(30) NOT NULL,
        Email NVARCHAR(120) NOT NULL CONSTRAINT DF_Borrowers_Email DEFAULT(''),
        Phone NVARCHAR(40) NOT NULL CONSTRAINT DF_Borrowers_Phone DEFAULT(''),
        ClassOrDepartment NVARCHAR(100) NOT NULL CONSTRAINT DF_Borrowers_ClassOrDepartment DEFAULT(''),
        IsActive BIT NOT NULL CONSTRAINT DF_Borrowers_IsActive DEFAULT(1),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Borrowers_CreatedAt DEFAULT(SYSDATETIME()),
        CONSTRAINT CK_Borrowers_Type CHECK (BorrowerType IN ('Student', 'Teacher', 'Staff', 'External'))
    );
END
GO

IF OBJECT_ID('dbo.Loans', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Loans
    (
        LoanId INT IDENTITY(1,1) PRIMARY KEY,
        AssetId INT NOT NULL,
        BorrowerId INT NOT NULL,
        IssuedByUserId INT NOT NULL,
        LoanDate DATE NOT NULL,
        ExpectedReturnDate DATE NOT NULL,
        ActualReturnDate DATE NULL,
        ReturnCondition NVARCHAR(30) NULL,
        ReturnNotes NVARCHAR(500) NOT NULL CONSTRAINT DF_Loans_ReturnNotes DEFAULT(''),
        IsReturned BIT NOT NULL CONSTRAINT DF_Loans_IsReturned DEFAULT(0),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Loans_CreatedAt DEFAULT(SYSDATETIME()),
        CONSTRAINT FK_Loans_Assets FOREIGN KEY (AssetId) REFERENCES dbo.Assets(AssetId),
        CONSTRAINT FK_Loans_Borrowers FOREIGN KEY (BorrowerId) REFERENCES dbo.Borrowers(BorrowerId),
        CONSTRAINT FK_Loans_Users FOREIGN KEY (IssuedByUserId) REFERENCES dbo.Users(UserId),
        CONSTRAINT CK_Loans_Dates CHECK (ExpectedReturnDate >= LoanDate),
        CONSTRAINT CK_Loans_ReturnCondition CHECK (ReturnCondition IS NULL OR ReturnCondition IN ('Good', 'Damaged', 'Needs Service'))
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Loans_AssetId_Active' AND object_id = OBJECT_ID('dbo.Loans'))
BEGIN
    CREATE UNIQUE INDEX IX_Loans_AssetId_Active
    ON dbo.Loans (AssetId)
    WHERE IsReturned = 0;
END
GO

IF OBJECT_ID('dbo.MaintenanceTickets', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.MaintenanceTickets
    (
        TicketId INT IDENTITY(1,1) PRIMARY KEY,
        AssetId INT NOT NULL,
        ReportedByUserId INT NOT NULL,
        ProblemDescription NVARCHAR(500) NOT NULL,
        Priority NVARCHAR(20) NOT NULL,
        TicketStatus NVARCHAR(20) NOT NULL,
        OpenDate DATE NOT NULL,
        ResolvedDate DATE NULL,
        RepairCost DECIMAL(10,2) NOT NULL CONSTRAINT DF_MaintenanceTickets_RepairCost DEFAULT(0),
        ResolutionNotes NVARCHAR(500) NOT NULL CONSTRAINT DF_MaintenanceTickets_ResolutionNotes DEFAULT(''),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_MaintenanceTickets_CreatedAt DEFAULT(SYSDATETIME()),
        UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_MaintenanceTickets_UpdatedAt DEFAULT(SYSDATETIME()),
        CONSTRAINT FK_MaintenanceTickets_Assets FOREIGN KEY (AssetId) REFERENCES dbo.Assets(AssetId),
        CONSTRAINT FK_MaintenanceTickets_Users FOREIGN KEY (ReportedByUserId) REFERENCES dbo.Users(UserId),
        CONSTRAINT CK_MaintenanceTickets_Priority CHECK (Priority IN ('Low', 'Medium', 'High', 'Critical')),
        CONSTRAINT CK_MaintenanceTickets_Status CHECK (TicketStatus IN ('Open', 'In Progress', 'Resolved', 'Cancelled')),
        CONSTRAINT CK_MaintenanceTickets_Cost CHECK (RepairCost >= 0)
    );
END
GO

IF OBJECT_ID('dbo.ActivityLog', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ActivityLog
    (
        LogId INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NULL,
        ActionType NVARCHAR(40) NOT NULL,
        EntityName NVARCHAR(60) NOT NULL,
        EntityId INT NULL,
        Description NVARCHAR(500) NOT NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_ActivityLog_CreatedAt DEFAULT(SYSDATETIME()),
        CONSTRAINT FK_ActivityLog_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId)
    );
END
GO

IF OBJECT_ID('dbo.AssetPhotos', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.AssetPhotos
    (
        PhotoId INT IDENTITY(1,1) PRIMARY KEY,
        AssetId INT NOT NULL,
        PhotoPath NVARCHAR(260) NOT NULL,
        Caption NVARCHAR(120) NOT NULL CONSTRAINT DF_AssetPhotos_Caption DEFAULT(''),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_AssetPhotos_CreatedAt DEFAULT(SYSDATETIME()),
        CONSTRAINT FK_AssetPhotos_Assets FOREIGN KEY (AssetId) REFERENCES dbo.Assets(AssetId)
    );
END
GO
