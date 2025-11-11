-- Library Management System Database Scripts
-- Create Database (Run this first if database doesn't exist)
-- CREATE DATABASE LibraryMS;
-- GO
-- USE LibraryMS;
-- GO

-- 1. Authors Table
CREATE TABLE Authors (
    AuthorId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(200) NOT NULL,
    Bio NVARCHAR(MAX),
    DateOfBirth DATE,
    Country NVARCHAR(50),
    IsDeleted BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL,
    DeletedAt DATETIME NULL
);

-- 2. Publishers Table
CREATE TABLE Publishers (
    PublisherId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Address NVARCHAR(255),
    City NVARCHAR(100),
    PostalCode NVARCHAR(20),
    Lane NVARCHAR(100),
    Country NVARCHAR(50),
    ContactNo NVARCHAR(50),
    ContactEmail NVARCHAR(100),
    IsDeleted BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL,
    DeletedAt DATETIME NULL
);

-- 3. Books Table
CREATE TABLE Books (
    BookId INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    ISBN NVARCHAR(50),
    AuthorId INT NOT NULL FOREIGN KEY REFERENCES Authors(AuthorId),
    PublisherId INT NOT NULL FOREIGN KEY REFERENCES Publishers(PublisherId),
    EditionId INT NULL,
    PublishedDate DATE,
    Price DECIMAL(10,2),
    NoOfCopies INT DEFAULT 0,
    Volume NVARCHAR(50),
    IsDeleted BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL,
    DeletedAt DATETIME NULL
);

-- 4. Book Editions Table
CREATE TABLE BookEditions (
    EditionId INT IDENTITY(1,1) PRIMARY KEY,
    BookId INT FOREIGN KEY REFERENCES Books(BookId),
    EditionNumber INT,
    PublishedYear INT,
    Notes NVARCHAR(MAX),
    IsDeleted BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL,
    DeletedAt DATETIME NULL
);

-- 5. Users Table
CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Serial_No VARCHAR(22),
    User_Email VARCHAR(256),
    [Password] VARCHAR(250),
    Start_Date DATE,
    End_Date DATE,
    Role_ID INT,
    Last_Modified DATE,
    Status_ID INT,
    Subscription_ID INT,
    ProfileKey VARCHAR(20),
    IsActive BIT DEFAULT 1,
    IsSignup BIT DEFAULT 0,
    IsDeleted BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL,
    DeletedAt DATETIME NULL
);

-- 6. Profiles Table
CREATE TABLE Profiles (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    User_Id INT FOREIGN KEY REFERENCES Users(Id),
    First_Name VARCHAR(1000),
    Last_Name VARCHAR(1000),
    Pronoun VARCHAR(1000),
    Headline TEXT,
    [Location] TEXT,
    Bio TEXT,
    Picture_Url VARCHAR(1000),
    Postal_Code DECIMAL(10,0),
    Cover_Url VARCHAR(1000),
    Last_Updated_Date DATE,
    Created_Date DATE,
    Email VARCHAR(100),
    Phone DECIMAL(15,0),
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL,
    DeletedAt DATETIME NULL,
    IsDeleted BIT DEFAULT 0
);

-- 7. Book Assignment Table
CREATE TABLE BookAssignment (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    AssignmentStartDate DATETIME,
    AssignmentEndDate DATETIME,
    AssignmentExtendDate DATETIME,
    ApprovedBy INT,
    Status INT,
    IsActive BIT DEFAULT 1,
    IsDeleted BIT DEFAULT 0,
    CreatedBy BIGINT,
    CreatedAt DATETIME DEFAULT GETDATE(),
    ModifiedBy BIGINT,
    UpdatedAt DATETIME NULL,
    DeletedAt DATETIME NULL,
    UserId INT FOREIGN KEY REFERENCES Users(Id),
    BookId INT FOREIGN KEY REFERENCES Books(BookId)
);

-- 8. Activity Log Table
CREATE TABLE ActivityLog (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    [Type] TEXT,
    ResourceName TEXT,
    Activity TEXT,
    ParamList TEXT,
    UserId INT FOREIGN KEY REFERENCES Users(Id),
    IsActive BIT DEFAULT 1,
    IsDeleted BIT DEFAULT 0,
    CreatedBy BIGINT,
    CreatedAt DATETIME DEFAULT GETDATE(),
    ModifiedBy BIGINT,
    UpdatedAt DATETIME NULL,
    DeletedAt DATETIME NULL
);

-- 9. Business Rules Table
CREATE TABLE BusinessRules (
    RuleId INT IDENTITY(1,1) PRIMARY KEY,
    RuleName NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX),
    Criteria NVARCHAR(500),
    IsActive BIT DEFAULT 1,
    IsDeleted BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL,
    DeletedAt DATETIME NULL
);

